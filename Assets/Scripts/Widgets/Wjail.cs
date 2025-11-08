using System.Collections;
using UnityEngine;

public class Wjail : Wcenter
{
    //button confirm methods
    //init widget with turns in jail

    [SerializeField] private GameObject buttonCard, buttonFight;
    private soPlayerCard so_PlayerCard;
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);

        player.turnsInJail++;
        messageText.text = "Turn [" +player.turnsInJail+ "] in Jail".ToUpper();
        if (player.HaveGetOutOfJailCard())
        {
            buttonCard.SetActive(true);
            so_PlayerCard = player.HaveGetOutOfJailCard();
        }
    }

    public void OnPayClicked()
    {
        //take money
        //activate turn buttons from hud
        Debug.Log("player is "+player.playerName);

        if (player.CanPlayerAfford(-1 * DataManager.Instance.bailMoney))
        {
            //player.ChangeMoneyOnHand(-5000);
            //AudioManager.Instance.PlayEffect(eEffect.spendMoney);
            //CanvasManager.Instance.hud.ActivateTurnButtons(true);
            //DiceManager.Instance.isDoubles = true;  //exceptance to get the roll button back from the hud
            //player.isInJail = false;
            //DestroySelf();
            Popup popup = new Popup(this.gameObject, nameof(OnPayConfirmed),
                "Pay Bail?","Do you want to pay "+ DataManager.Instance.bailMoney+"?",
                "Yes", "No");
            AudioManager.Instance.PlayEffect(eEffect.confirm);
            CanvasManager.ShowCanvasMessage(popup);
        }
        else AudioManager.Instance.PlayEffect(eEffect.noGo);
        
    }
    public void OnPayConfirmed()
    {
        player.ChangeMoneyOnHand(-1 * DataManager.Instance.bailMoney);
        AudioManager.Instance.PlayEffect(eEffect.spendMoney);
        CanvasManager.Instance.hud.ActivateTurnButtons(true);
        DiceManager.Instance.isDoubles = true;  //exceptance to get the roll button back from the hud
        player.isInJail = false;
        DestroySelf();
    }

    public void OnTryForDoublesClicked()
    {
        StartCoroutine(WaitForDie());
    }

    public void OnUseJailCardClicked()
    {
        //AudioManager.Instance.PlayEffect(eEffect.confirm);
        //CanvasManager.Instance.hud.ActivateTurnButtons(true);
        //DiceManager.Instance.isDoubles = true;  //exceptance to get the roll button back from the hud
        //player.isInJail = false;
        //DestroySelf();
        Popup popup = new Popup(this.gameObject, nameof(OnUseJailCardConfirmed),
                "GET OUT OF JAIL?", "Use get out of Jail free card?<br>This will remove it from your inventory.",
                "Yes", "No");
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.ShowCanvasMessage(popup);
    }

    public void OnUseJailCardConfirmed()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.hud.ActivateTurnButtons(true);
        DiceManager.Instance.isDoubles = true;  //exceptance to get the roll button back from the hud
        player.isInJail = false;
        player.cardManager.RemoveCardFromList(so_PlayerCard);
        DestroySelf();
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
        int dieRoll = DiceManager.Instance.GetDieResultOnBoard();
        yield return new WaitForSeconds(CameraManager.Instance.moveDelay);
        
        if (DiceManager.Instance.isDoubles || player.turnsInJail >= 3)
        {
            CanvasManager.Instance.hud.bottomPanel.gameObject.SetActive(false);
            player.MovePlayer(dieRoll);
            CanvasManager.Instance.hud.ActivateTurnButtons(true);
            DiceManager.Instance.isDoubles=false;
            player.ResetJailInfo();
            Destroy(this.gameObject);
        }
        else
        {
            AudioManager.Instance.PlayEffect(eEffect.noGo);
            PlayerManager.Instance.AdvanceCurPlayer();
            Destroy(this.gameObject);

        }
    }

}
