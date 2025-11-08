using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class WcenterRent : Wcenter
    
{
    int rentAmount;
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);

        rentAmount = 0;

        Player owner = PlayerManager.Instance.WhoOwnsSpot(_soSpot);
        if (_soSpot.propertyGroup == ePropertyGroup.shipDock)
        {
            //rent is based on die roll * multiplier based on how many shipDocks properties a player owns
            int multiplierIndex = owner.propertyManager.propGroupsOwned[(int)_soSpot.propertyGroup] -1;
            int multiplier = _soSpot.propertyRents[multiplierIndex];
            rentAmount = DiceManager.Instance.GetDieResultOnBoard() * multiplier;
            Debug.Log("<color=yellow>rent amount found is " + multiplier + " * " + (rentAmount / multiplier)+"</color>");
        }
        else if(_soSpot.propertyGroup == ePropertyGroup.worldGovernment)
        {
            //rent is based on how many WG properties a player owns

            //TODO: replace 0 with a reference to how many WG's a player owns
            int wgIndex = owner.propertyManager.propGroupsOwned[(int)_soSpot.propertyGroup] - 1;
            rentAmount = _soSpot.propertyRents[wgIndex];
        }
        else
        {
            //rent is based on how many houses the owner has on the property

            rentAmount = _soSpot.propertyRents[0];
        }
        messageText.text = "Pay rent of " + _soSpot.spotName + " for $" + rentAmount + "?";

    }

    public void OnPayPressed()
    {
        PlayerManager pm = PlayerManager.Instance;

        //TODO: make rent read from the spot and how many houses it has
        string message = "Are you sure you wish to pay " +
            so_spot.spotName + " for $" + rentAmount + "?";

        Popup mInfo = new Popup(this.gameObject, nameof(OnPayConfirmed),
            "PAY RENT?", message, "Yes", "No");
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.ShowCanvasMessage(mInfo);
    }

    public void OnPayConfirmed()
    {
        Player _owner = PlayerManager.Instance.WhoOwnsSpot(so_spot);
        PlayerManager.Instance.PayRent(_owner, rentAmount);
        AudioManager.Instance.PlayEffect(eEffect.spendMoney);
        PlayerManager.Instance.VerifyMoneyBalance();
        DestroySelf();
    }
}
