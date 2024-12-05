using System.Collections;
using UnityEngine;

public class Wjail : Wcenter
{
    //button confirm methods
    //init widget with turns in jail

    //[SerializeField] private GameObject buttonCard, buttonFight;
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);

        messageText.text = "Turn [" +player.turnsInJail+ "] in Jail".ToUpper();
        player.turnsInJail++;
    }

    public void OnPayClicked()
    {
        //take money
        //activate turn buttons from hud
        Debug.Log("player is "+player.playerName);

        if (player.CanPlayerAfford(-5000))
        {
            player.ChangeMoneyOnHand(-5000);
            AudioManager.Instance.PlayEffect(eEffect.spendMoney);
            CanvasManager.Instance.hud.ActivateTurnButtons(true);
            DiceManager.Instance.isDoubles = true;  //exceptance to get the roll button back from the hud
            player.isInJail = false;
            DestroySelf();
        }
        else AudioManager.Instance.PlayEffect(eEffect.noGo);
        
    }

    public void OnTryForDoublesClicked()
    {
        StartCoroutine(WaitForDie());
    }

    public void OnUseJailCardClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnFightTheWardenClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    IEnumerator WaitForDie()
    {
        //get die result
        //if the doubles bool is true, move the character
        //else end the turn
        int dieRoll = DiceManager.Instance.GetDieResult();
        yield return new WaitForSeconds(CameraManager.Instance.moveDelay);
        
        if (DiceManager.Instance.isDoubles)
        {
            CanvasManager.Instance.hud.bottomPanel.gameObject.SetActive(false);
            player.MovePlayer(dieRoll);
            CanvasManager.Instance.hud.ActivateTurnButtons(true);
            DiceManager.Instance.isDoubles=false;
            player.isInJail = false;
            Destroy(this.gameObject);
        }
        else
        {
            //TODO: exception when players # of turns in jail is @ 3
            AudioManager.Instance.PlayEffect(eEffect.noGo);
            PlayerManager.Instance.AdvanceCurPlayer();
            Destroy(this.gameObject);
        }
    }

}
