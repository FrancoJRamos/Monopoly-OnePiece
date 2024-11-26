

public class WcenterGetCard : Wcenter
{
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);
        //TODO: load card from card types (community, chance, character)
        //set image here
        messageText.text = "You got a " + _soSpot.posType.ToString().ToUpper() + " card!";
    }

    

    public void OnConfirmClicked()
    {
        //pass in an action from the card being loaded
        //load action
        DestroySelf();
    }
}
