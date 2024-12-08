using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardOwnership
{
    public string cardName;
    public soPlayerCard so_PlayerCard;

    public CardOwnership(soPlayerCard _soPlayerCard)
    {
        cardName = _soPlayerCard.name;
        so_PlayerCard = _soPlayerCard;
    }
}

public class CardManager : MonoBehaviour
{
    public List<CardOwnership> listCardsOwned;

    private void Awake()
    {
        listCardsOwned = new List<CardOwnership>();
    }

    public void AddCardToList(soPlayerCard _soPlayerCard)
    {
        listCardsOwned.Add(new CardOwnership(_soPlayerCard));
    }

    public void RemoveCardFromList(soPlayerCard _soPlayerCard)
    {
        foreach (CardOwnership c in listCardsOwned)
        {
            if (c.so_PlayerCard == _soPlayerCard)
            {
                listCardsOwned.Remove(c);
                return; //delete one copy of the card from inventory and stop
            }
        }
        
    }

    public void ClearCardList()
    {
        listCardsOwned = new List<CardOwnership>();
    }
}
