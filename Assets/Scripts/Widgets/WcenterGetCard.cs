using UnityEngine;

public class WcenterGetCard : Wcenter
{
    private soPlayerCard so_PlayerCard;
    public override void InitWidget(soSpot _soSpot)
    {
        base.InitWidget(_soSpot);
        //TODO: load card from card types (community, chance, character)
        //set image here
        messageText.text = "You got a " + _soSpot.posType.ToString().ToUpper() + " card!";
        so_PlayerCard = GetRandomCard(_soSpot);
        if (so_PlayerCard != null) messageImage.sprite = so_PlayerCard.cardFront;
        else
        {
            Debug.Log("<color=orange> card not found</color>");
            messageImage.sprite = Board.Instance.defaultBoardSprite;
        }
    }

    public void OnConfirmClicked()
    {
        //pass in an action from the card being loaded
        //load action

        if(so_PlayerCard != null)
        {
            switch (so_PlayerCard.cardEffect)
            {
                case eCardEffect.none:
                    //resolve effects here
                    break;
                case eCardEffect.outOfJail:
                case eCardEffect.statBoost:
                case eCardEffect.spotTrap:
                case eCardEffect.addTurn:
                    //add to inventory
                    player.cardManager.AddCardToList(so_PlayerCard);
                    break;
                default:
                    break;
            }
        }

        PlayerManager.Instance.VerifyMoneyBalance();
        DestroySelf();
    }

    private soPlayerCard GetRandomCard (soSpot _soSpot)
    {
        soPlayerCard newCard = null;
        int upperBounds;
        if(_soSpot.posType == ePosType.chance)
        {
            Debug.Log("looking for chance card");
            upperBounds = GameManager.Instance.so_ref.ChanceCards.Length;
            int index = Random.Range(0, upperBounds);
            newCard = GameManager.Instance.so_ref.ChanceCards[index];
        }
        if (_soSpot.posType == ePosType.chest)
        {
            Debug.Log("looking for chest card");
            upperBounds = GameManager.Instance.so_ref.ChanceCards.Length;
            int index = Random.Range(0, upperBounds);
            newCard = GameManager.Instance.so_ref.ChestCards[index];
        }
        return newCard;
    } 
}
