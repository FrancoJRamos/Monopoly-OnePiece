using UnityEngine;

public enum ePos { ReverseMountain, WhiskeyPeak, CommChest1, LittleGarden, MarineBribe, MarineBaseG8, DrumIsland, Chance1, Alabasta, Jaya, ImpelDown_Visiting, Skypiea,
                     ShipDockParadise, LongRingLongLand, Water7, EniesLobby, MechaIsland, CommChest2, LittleEastBlue, ThrillerBark, SabaodyArchipelago, FishmanIsland,
                     Chance2, GreenBit, Dressrosa, PunkHazard, BuggyDeliveries, Fullalead, ShipDockNewWorld, WholeCake, MaryGeoise, Zou, Wano, CommChest3, Onigashima,
                     Egghead, Chance3, Elbaph, CelstialBribe, Lodestar, terminator}
public enum ePosType { property, bribe, chest, chance, free, toJail }

public enum ePropertyGroup { none, navyBlue, babyBlue, pink, orange, red, yellow, green ,blue, worldGovernment, shipDock}

[CreateAssetMenu(fileName = "New Spot", menuName = "Create Spot")]
public class soSpot : ScriptableObject
{
    public ePos pos;
    public ePosType posType;
    public string spotName;

    [Header ("Property")]
    public ePropertyGroup propertyGroup;
    public int propertyCost;
    public int propertyMortgage;
    public int[] propertyRents = new int[6];
    public Sprite propertyArtActive;
    public Sprite propertyArtMortgaged;
    public Sprite propertyIcon;

}
