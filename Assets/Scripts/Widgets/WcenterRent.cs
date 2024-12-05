using UnityEngine;

public class WcenterRent : Wcenter
{
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);

        messageText.text = "Pay rent of " + _soSpot.spotName + "for $" + _soSpot.propertyRents[0] + "?";

    }

    public void OnPayPressed()
    {
        PlayerManager pm = PlayerManager.Instance;
        if (pm.players[pm.curPlayerIndex].CanPlayerAfford(so_spot.propertyRents[0]))
        {
            string message = "Are you sure you wish to pay " +
            so_spot.spotName + " for $" + so_spot.propertyRents[0] + "?";


            Popup mInfo = new Popup(this.gameObject, nameof(OnPayConfirmed),
                "PAY RENT?", message, "Yes", "No");
            AudioManager.Instance.PlayEffect(eEffect.confirm);
            CanvasManager.ShowCanvasMessage(mInfo);
        }
        else
        {
            AudioManager.Instance.PlayEffect(eEffect.noGo);
        }
    }

    public void OnPayConfirmed()
    {
        Player _owner = PlayerManager.Instance.WhoOwnsSpot(so_spot);
        PlayerManager.Instance.PayRent(_owner, so_spot.propertyRents[0]);
        AudioManager.Instance.PlayEffect(eEffect.spendMoney);
        DestroySelf();
    }
}
