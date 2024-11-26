public class WcenterEvent : Wcenter
{
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);
        string newMessage="";
        switch (_soSpot.posType)
        {
            //change message here
            case ePosType.free:
                newMessage = "You landed on: " + _soSpot.spotName + ".";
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
        DestroySelf();
    }
}
