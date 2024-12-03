using UnityEngine;

public class WcenterBribe : Wcenter
{
    [SerializeField] private GameObject button2000, button750, button10;

    private int bribeValue;
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);
        //change header text (based on soSpot)
        //change message text (based on soSpot)

        //turn on button arrangement based on soSpot
        if(so_spot.pos == ePos.MarineBribe)
        {
            headerText.text = "BRIBE THE NAVY";
            messageText.text = "Encountered the Navy, bribe them and get away!";

            button2000.SetActive(true);
            button10.SetActive(true);
        }
        if (so_spot.pos == ePos.CelstialBribe)
        {
            headerText.text = "PAY THE HEAVENLY TRIBUTE";
            messageText.text = "Encounterd the Celestial Dragons.<br>Pay your Tribute and get away!";

            button750.SetActive(true);
        }
    }

    public void OnPay10Pressed()
    {
        //update to have correct information

        bribeValue = Mathf.RoundToInt(player.playerMoney * 0.1f);
        if (player.CanPlayerAfford(bribeValue))
        {
            string message = "Are you sure you wish to pay $ " + bribeValue + "?";

            //Debug.Log("<color=orange>buy info is passing</color>");

            //TODO: find a way to pass a value into onPay confrimed from nameof
            Popup mInfo = new Popup(this.gameObject, nameof(OnPayConfirmed),
                "PAY BRIBE?", message, "Yes", "No");
            AudioManager.Instance.PlayEffect(eEffect.confirm);
            CanvasManager.ShowCanvasMessage(mInfo);
        }
        else
        {
            AudioManager.Instance.PlayEffect(eEffect.noGo);
        }
    }

    public void OnPay2000Pressed()
    {
        bribeValue = 2000;
        if (player.CanPlayerAfford(bribeValue))
        {
            string message = "Are you sure you wish to pay $ " +bribeValue +"?";

            //Debug.Log("<color=orange>buy info is passing</color>");

            //TODO: find a way to pass a value into onPay confrimed from nameof
            Popup mInfo = new Popup(this.gameObject, nameof(OnPayConfirmed),
                "PAY BRIBE?", message, "Yes", "No");
            AudioManager.Instance.PlayEffect(eEffect.confirm);
            CanvasManager.ShowCanvasMessage(mInfo);
        }
        else
        {
            AudioManager.Instance.PlayEffect(eEffect.noGo);
        }
    }

    public void OnPay750()
    {
        bribeValue = 750;
        if (player.CanPlayerAfford(bribeValue))
        {
            string message = "Are you sure you wish to pay $ " + bribeValue + "?";

            //Debug.Log("<color=orange>buy info is passing</color>");

            //TODO: find a way to pass a value into onPay confrimed from nameof
            Popup mInfo = new Popup(this.gameObject, nameof(OnPayConfirmed),
                "PAY TRIBUTE?", message, "Yes", "No");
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
        player.ChangeMoneyOnHand(-1 * bribeValue);
        AudioManager.Instance.PlayEffect(eEffect.spendMoney);
        DestroySelf();
    }
}
