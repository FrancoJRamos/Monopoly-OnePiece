using UnityEngine;

public class WcenterPurchase : Wcenter
{
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);
        messageText.text = "Purchase " + _soSpot.spotName + "for $" + _soSpot.propertyCost + "?";
        
    }

    public void OnBuyPressed()
    {
        string message = "Are you sure you wish to buy " +
            so_spot.spotName + " for $" + so_spot.propertyCost + "?";

        Debug.Log("<color=orange>buy info is passing</color>");

        Popup mInfo = new Popup(this.gameObject, nameof(OnBuyConfirmed),
            "BUY PROPERTY?", message, "Yes", "No");
        CanvasManager.ShowCanvasMessage(mInfo);
    }

    public void OnBuyConfirmed()
    {
        player.propertyManager.BuyProperty(so_spot);
        DestroySelf();
    }
}
