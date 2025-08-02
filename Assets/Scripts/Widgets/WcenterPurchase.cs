using UnityEngine;

public class WcenterPurchase : Wcenter
{
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);
        messageText.text = "Purchase " + _soSpot.spotName + " for $" + _soSpot.propertyCost + "?";
        
    }

    public void OnBuyPressed()
    {
        PlayerManager pm = PlayerManager.Instance;
        if (pm.players[pm.curPlayerIndex].CanPlayerAfford(so_spot.propertyCost))
        {
            string message = "Are you sure you wish to buy " +
            so_spot.spotName + " for $" + so_spot.propertyCost + "?";

            Debug.Log("<color=orange>buy info is passing</color>");

            Popup mInfo = new Popup(this.gameObject, nameof(OnBuyConfirmed),
                "BUY PROPERTY?", message, "Yes", "No");
            AudioManager.Instance.PlayEffect(eEffect.confirm);
            CanvasManager.ShowCanvasMessage(mInfo);
        }
        else
        {
            AudioManager.Instance.PlayEffect(eEffect.noGo);
        }
    }

    public void OnBuyConfirmed()
    {
        player.propertyManager.BuyProperty(so_spot);
        player.ChangeMoneyOnHand(-1*so_spot.propertyCost);
        AudioManager.Instance.PlayEffect(eEffect.spendMoney);
        DestroySelf();
    }
}
