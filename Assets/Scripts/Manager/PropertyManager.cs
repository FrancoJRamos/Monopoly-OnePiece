using System.Collections.Generic;
using UnityEngine;

[System.Serializable]   //can be writen to using a constructor?
public class PropertyOwnership
{
    public string propName;
    public soSpot so_Spot;
    public bool isMortgaged;
    public int flagAmt;

    public PropertyOwnership (soSpot _soSpot, bool _isMortgaged, int _flagAmt)  //constructor to make a new property ownership
    {
        so_Spot = _soSpot;
        propName = so_Spot.spotName;
        isMortgaged = _isMortgaged;
        flagAmt = _flagAmt;
    }
}

public class PropertyManager : MonoBehaviour
{
    public List<PropertyOwnership> listPropertiesOwned;

    private void Awake()
    {
        listPropertiesOwned = new List<PropertyOwnership>();
    }

    public void BuyProperty(soSpot _soSpot)
    {
        listPropertiesOwned.Add(new PropertyOwnership(_soSpot, false, 0));  //currently doesn't support trading by always passing 0
    }

    public void ClearPropertyList()
    {
        listPropertiesOwned = new List<PropertyOwnership>();
    }
}
