using UnityEngine;

public class WcenterEvent : Wcenter
{
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);
        headerText.text = _soSpot.spotName.ToUpper();
        string newMessage="";
        switch (_soSpot.posType)
        {
            //change message here
            case ePosType.free:
                //newMessage = "You landed on: " + _soSpot.spotName + ".";
                switch (_soSpot.pos)
                {
                    case ePos.ReverseMountain:
                        newMessage = "Just entered Reverse Mountain,<br>Welcome to Paradise!";
                        break;
                    case ePos.ImpelDown_Visiting:
                        newMessage = "On the outskirts of Impel Down, <br> Be on your best Behavior!";
                        break;
                    case ePos.SabaodyArchipelago:
                        newMessage = "At the edge of Paradise, <br> Prepare for the New World!";
                        break;
                }
                break;
            case ePosType.toJail:
                newMessage = "You were caught in the Holy Land. <br> Go to Jail";
                break;
            default:
                newMessage = "[message not found]";
                break;
        }
        messageText.text = newMessage;
    }

    public void OnConfirmClicked()
    {
        Debug.Log("position found: " + so_spot.pos);

        if (so_spot.pos != ePos.MaryGeoise)
        {
            AudioManager.Instance.PlayEffect(eEffect.confirm);
        }
        else
        {
            Debug.Log("Confirm exception found");
            GoToJailConfirmed();
        }

        //AudioManager.Instance.PlayEffect(eEffect.confirm);
        DestroySelf();
    }

    public void GoToJailConfirmed()
    {
        //TODO: send player to jail and end turn
        player.GoToJail();
        //PlayerManager.Instance.AdvanceCurPlayer();
    }
}
