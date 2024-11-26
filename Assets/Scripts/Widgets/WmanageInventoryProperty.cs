

public class WmanageInventoryProperty : WmanageInventory
{
    PropertyOwnership property_Ownership;
    public void InitWidget(PropertyOwnership _ownership)
    {
        property_Ownership = _ownership;
        if (!_ownership.isMortgaged)
        {
            buttonObject.image.sprite = _ownership.so_Spot.propertyArtActive;
        }
        else
        {
            if (_ownership.so_Spot.propertyArtMortgaged) buttonObject.image.sprite = _ownership.so_Spot.propertyArtMortgaged;
            else buttonObject.image.sprite = Board.Instance.defaultBoardSprite;
        }
    }

    public override void OnPropertyClicked()
    {

        base.OnPropertyClicked();
        CanvasManager.Instance.ShowCanvasMoreInfo(property_Ownership);
    }
}
