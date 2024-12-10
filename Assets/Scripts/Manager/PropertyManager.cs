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
    [NamedArray(typeof(ePropertyGroup))] public int[] propGroupsOwned;
    public List<PropertyOwnership> listPropertiesOwned;

    private void Awake()
    {
        listPropertiesOwned = new List<PropertyOwnership>();
        propGroupsOwned = new int[System.Enum.GetValues(typeof(ePropertyGroup)).Length];
    }

    public void BuyProperty(soSpot _soSpot)
    {
        listPropertiesOwned.Add(new PropertyOwnership(_soSpot, false, 0));  //currently doesn't support trading by always passing 0
        propGroupsOwned[(int)_soSpot.propertyGroup]++;
    }

    public void ClearPropertyList()
    {
        listPropertiesOwned = new List<PropertyOwnership>();
    }
}
