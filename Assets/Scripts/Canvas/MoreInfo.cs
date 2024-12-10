using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoreInfo : MonoBehaviour
{
    public Image cardArt, propArt, infoIcon, headerImage;
    public TMP_Text description, headertext;

    public GameObject buttonUse, buttonBuy, buttonSell, grpMortgage, buttonMortgage, buttonUnMortgage;

    private GameObject[] buttonsCardCurPlayer;
    private GameObject[] buttonsPropertyCurPlayer;

    private PropertyOwnership property_Ownership;
    [NamedArray(typeof(ePropertyGroup))] public int[] upgradeLimitProperties;
    public void InitCanvas(PropertyOwnership _ownership = null)
    {
        buttonsCardCurPlayer = new[] {buttonUse};
        buttonsPropertyCurPlayer = new[] { buttonBuy, buttonSell };
        

        if (_ownership != null) //set buttons for a property
        {
            property_Ownership = _ownership;
            ToggleMortgage(_ownership.isMortgaged);

            
            PlayerManager pm = PlayerManager.Instance;
            Player owner = pm.WhoOwnsSpot(_ownership.so_Spot);
            ePropertyGroup prop_Group = _ownership.so_Spot.propertyGroup;

            if (owner == pm.players[pm.curPlayerIndex])
            {
                //show the buttons if a player has all props in a group
                if (owner.propertyManager.propGroupsOwned[(int)prop_Group] >= upgradeLimitProperties[(int)prop_Group])
                {
                    Debug.Log("all color groups owned");
                    foreach (GameObject g in buttonsPropertyCurPlayer)
                    {
                        g.SetActive(true);
                    }
                }

                grpMortgage.SetActive(true);
                //foreach (GameObject g in buttonsPropertyCurPlayer)
                //{
                //    g.SetActive(true);
                //}
            }

            headerImage.color = FindSoSpotColor.GetHeaderBGColor(_ownership.so_Spot);
            headertext.color = FindSoSpotColor.GetHeaderTextColor(_ownership.so_Spot);

            cardArt.gameObject.SetActive(false);

            infoIcon.sprite = _ownership.so_Spot.propertyIcon;

            UpdatePropertyArt();
            UpdatePropertyDescription();
        }
    }

    private void UpdatePropertyDescription()
    {
        description.text = "[Property Flavor Text]";
        description.text += "<br>Current Flags: "+property_Ownership.flagAmt;
    }

    private void UpdatePropertyArt()
    {
        if (property_Ownership.isMortgaged != true) propArt.sprite = property_Ownership.so_Spot.propertyArtActive;
        else if (property_Ownership.so_Spot.propertyArtMortgaged) propArt.sprite = property_Ownership.so_Spot.propertyArtMortgaged;
        else propArt.sprite = Board.Instance.defaultBoardSprite;
    }

    public void ToggleMortgage(bool _state)
    {
        buttonMortgage.SetActive(!_state);
        buttonUnMortgage.SetActive(_state);
    }

    public void OnUseClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
        //TODO: handle events from cards
    }

    public void OnBuyClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
        //TODO: 
        //  check that they own all colors in a group
        //  take money from player
        //  add flag to property ownership
    }

    public void OnSellClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
        //TODO: opposite of buy clicked
    }

    public void OnMortgageClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnUnMortgageClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnReturnClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.cancel);
        Destroy(this.gameObject);
    }
}
