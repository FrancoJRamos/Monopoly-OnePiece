using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using System;


[Serializable]public enum PlayerCombatRole { none, aggresor, defender }
[Serializable]public enum PlayerCombatResponse { none, attack, defend, evade}
public class Combat : MonoBehaviour
{
    ///<summary>
    /// Behaviors:
    /// Initialize a canvas using two player infos passed in from combat manager
    /// Objects to initillize per player
    ///     name
    ///     hp
    ///     atk
    ///     def
    ///     evade
    ///     Options
    /// Update who is the active player
    /// Display Options to player based on phase (aggresion or response)
    ///     During Aggresion:
    ///     Attack
    ///     Card
    ///     During Response:
    ///     Defend
    ///     Evade
    /// </summary>
    /// 

    //[SerializeField] GameObject toggle;
    [Header("Player 1 Fields")]
    [SerializeField] TMP_Text p1Name;
    [SerializeField] TMP_Text p1HpValue, p1AtkValue, p1DefValue, p1EvadeValue, p1CurrentMoney, p1CurrentBounty,p1DieResultText;
    [SerializeField] Image p1Icon, p1Color;
    //[SerializeField] GameObject p1AttackButtons, p1RetaliationButtons;
    [Header("Player 2 Fields")]
    [SerializeField] TMP_Text p2Name;
    [SerializeField] TMP_Text p2HpValue, p2AtkValue, p2DefValue, p2EvadeValue, p2CurrentMoney, p2CurrentBounty, p2DieResultText;
    [SerializeField] Image p2Icon, p2Color;
    //[SerializeField] GameObject p2DefendButtons, p2RetaliationButtons;

    private int combatPhase;    //0: p1 attacks, 1: p2 defends and resolves attack, 2: p2 retaliates, 3:p1 defends and resolves retalitation
    public List<GameObject> combatPhaseButtonGroupList;  //store button groups in this list and turn them on/off deppending on the current combat phase

    private Player aggresor, defender;

    private int aggresorDie = 0, defenderDie = 0;

    public void InitiallizeCanvas(Player _aggresor, Player _defender)
    {
        //Initialize player variables for aggresor and defender
        aggresor = _aggresor;
        defender = _defender;
        //Player 1 text updates
        p1Name.text = _aggresor.so_PlayerPiece.playerPieceName;
        p1HpValue.text = _aggresor.playerCurrentHp.ToString();
        p1AtkValue.text = (_aggresor.so_PlayerPiece.playerPieceATK + _aggresor.playerAtkAugment).ToString();
        p1DefValue.text = (_aggresor.so_PlayerPiece.playerPieceDEF + _aggresor.playerDefAugment).ToString();
        p1EvadeValue.text = (_aggresor.so_PlayerPiece.playerPieceEvade + _aggresor.playerEvadeAugment).ToString();
        p1Icon.sprite = _aggresor.so_PlayerPiece.playerPieceArtActive;
        p1Color.color = _aggresor.so_PlayerPiece.playerPieceColor;
        p1DieResultText.gameObject.SetActive(false);
        //Player 2 text updates
        p2Name.text = _defender.so_PlayerPiece.playerPieceName;
        p2HpValue.text = _defender.playerCurrentHp.ToString();
        p2AtkValue.text = (_defender.so_PlayerPiece.playerPieceATK + _defender.playerAtkAugment).ToString();
        p2DefValue.text = (_defender.so_PlayerPiece.playerPieceDEF + _defender.playerDefAugment).ToString();
        p2EvadeValue.text = (_defender.so_PlayerPiece.playerPieceEvade + _defender.playerEvadeAugment).ToString();
        p2Icon.sprite = _defender.so_PlayerPiece.playerPieceArtActive;
        p2Color.color = _defender.so_PlayerPiece.playerPieceColor;
        p2DieResultText.gameObject.SetActive(false);

        combatPhase = 0;
        SwitchCombatPhase();
    }

    private void SwitchCombatPhase() //to be called after a button has been pressed in the combat menu.
    {
        for (int i = 0; i < combatPhaseButtonGroupList.Count; i++)
        {
            combatPhaseButtonGroupList[i].SetActive(false);
            //DEBUG: make sure combat phase is increasing and breaks once it excedes the number of button groups in the canvas
            //Debug.Log("combat groups have been turned off: " + i + "times");
        }

        if (combatPhase >= combatPhaseButtonGroupList.Count)
        {
            //TODO: Resolve combat damage coming into here
            Debug.Log("Combat Phase Exceeded Expected Count of: "+ combatPhaseButtonGroupList.Count+" with: "+combatPhase);
            StartCoroutine(nameof(DelayCombatDestroy));
        }
        else
        {
            combatPhaseButtonGroupList[combatPhase].SetActive(true);
        }
        combatPhase++;
    }

    public void PlayerAttacks(playerCombatRoleComponent combatRole) //to be called when attack button is pressed in the canvas UI
    {
        switch (combatRole.myCombatRoleEnum)
        {
            default:
            case PlayerCombatRole.none:
                Debug.Log("<color=red>combat role not found</color>");
                break;
            case PlayerCombatRole.aggresor:
                //TODO: get random number from one dice
                // Adjust using character stat, Store as number to beat 
                aggresorDie = DiceManager.Instance.RoleDiceForCombat();  //result from dice
                aggresorDie += aggresor.so_PlayerPiece.playerPieceATK + aggresor.playerAtkAugment; //result augmented by stats
                StartCoroutine(nameof(DelayDieValueUpdate), combatRole);
                Debug.Log("Need to beat a: " + aggresorDie);
                break;
            case PlayerCombatRole.defender:
                defenderDie = DiceManager.Instance.RoleDiceForCombat();  //result from dice
                defenderDie += defender.so_PlayerPiece.playerPieceATK + defender.playerAtkAugment; //result augmented by stats
                StartCoroutine(nameof(DelayDieValueUpdate), combatRole);
                Debug.Log("Need to beat a: " + defenderDie);
                break;
        }
        //TurnOffButtonsWhenPressed();
        StartCoroutine(nameof(DelaySwitchCombat));
    }

    public void PlayerRetaliates(playerCombatRoleComponent combatRole)
    {


        if (combatRole.myResponseEnum == PlayerCombatResponse.defend)
        {
            switch (combatRole.myCombatRoleEnum)
            {
                default:
                case PlayerCombatRole.none:
                    Debug.Log("<color=red>combat role not found</color>");
                    break;
                case PlayerCombatRole.aggresor:
                    aggresorDie = DiceManager.Instance.RoleDiceForCombat();  //result from dice
                    aggresorDie += aggresor.so_PlayerPiece.playerPieceDEF + aggresor.playerDefAugment; //result augmented by stats
                    StartCoroutine(nameof(DelayDieValueUpdate), combatRole);
                    Debug.Log("Going to throw a : " + aggresorDie);
                    break;
                case PlayerCombatRole.defender:
                    defenderDie = DiceManager.Instance.RoleDiceForCombat();  //result from dice
                    defenderDie += defender.so_PlayerPiece.playerPieceDEF + defender.playerDefAugment; //result augmented by stats
                    StartCoroutine(nameof(DelayDieValueUpdate), combatRole);
                    Debug.Log("Going to throw a : " + defenderDie);
                    break;
            }

            //Debug.Log("DO defense calculations here");
            DamageDefenseCalculations(combatRole);
        }
        else if (combatRole.myResponseEnum == PlayerCombatResponse.evade)
        {
            Debug.Log("Do evade calculations here");
        }

        //TurnOffButtonsWhenPressed();
        //Disable Button Group here
        StartCoroutine(nameof(DelaySwitchCombat));
    }

    private void DamageDefenseCalculations(playerCombatRoleComponent combatRole)
    {
        int totalDamage = 0;
        if (combatRole.myCombatRoleEnum == PlayerCombatRole.aggresor)
        {
            totalDamage = aggresorDie - defenderDie;
            if (totalDamage <= 0) { totalDamage = 1; }
            Debug.Log("Defender takes: " + totalDamage + " damage");
        }
        else if (combatRole.myCombatRoleEnum == PlayerCombatRole.defender) 
        {
            totalDamage = defenderDie - aggresorDie;
            if (totalDamage <= 0) { totalDamage = 1; }
            Debug.Log("Aggresor takes: " + totalDamage + " damage");
        }

        

    }

    public void PlayerDebug(playerCombatRoleComponent _role)
    {
        SwitchCombatPhase();
    }

    IEnumerator DelaySwitchCombat()
    {
        yield return new WaitForSeconds(DiceManager.Instance.diceTiming);
        SwitchCombatPhase();

    }

    IEnumerator DelayDieValueUpdate(playerCombatRoleComponent combatRole)
    {
        yield return new WaitForSeconds(DiceManager.Instance.diceTiming);

        switch (combatRole.myCombatRoleEnum)
        {
            default:
            case PlayerCombatRole.none:
                Debug.Log("<color=red>combat role not found</color>");
                break;
            case PlayerCombatRole.aggresor:
                p1DieResultText.text = aggresorDie.ToString();
                p1DieResultText.gameObject.SetActive(true);
                break;
            case PlayerCombatRole.defender:
                p2DieResultText.text = defenderDie.ToString();
                p2DieResultText.gameObject.SetActive(true);
                break;
        }
    }

    IEnumerator DelayCombatDestroy()
    {
        yield return new WaitForSeconds(2f);
        Destroy(this.gameObject);
    }

    public void PlayerAttackDebug(playerCombatRoleComponent combatRole)
    {
        Debug.Log(combatRole.myCombatRoleEnum);
        SwitchCombatPhase();
    }

    public void PlayerResponds(PlayerCombatRole _combatRole)
    {
        switch (_combatRole)
        {
            default:
            case PlayerCombatRole.none:
                break;
            case PlayerCombatRole.aggresor:
                break;
            case PlayerCombatRole.defender:
                break;
        }
    }


    private void TurnOffButtonsWhenPressed()
    {
        GameObject buttonGroup = combatPhaseButtonGroupList[combatPhase];
        Button[] buttonsArray = buttonGroup.GetComponentsInChildren<Button>();
        foreach (Button button in buttonsArray)
        {
            button.interactable = false;
        }
    }
}
