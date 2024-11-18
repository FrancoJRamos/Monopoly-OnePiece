using UnityEngine;

public enum ePos { ReverseMountain, WhiskeyPeak, CommChest1, LittleGarden, MarineBribe, MarineBaseG8, DrumIsland, Chance1, Alabasta, Jaya, ImpelDown_Visiting, Skypiea,
                     ShipDockParadise, LongRingLongLand, Water7, EniesLobby, MechaIsland, CommChest2, LittleEastBlue, ThrillerBark, SabaodyArchipelago, FishmanIsland,
                     Chance2, GreenBit, Dressrosa, PunkHazard, BuggyDeliveries, Fullalead, ShipDockNewWorld, WholeCake, MaryGeouise, Zou, Wano, CommChest3, Onigashima,
                     Egghead, Chance3, Elbaph, CelstialBribe, Lodestar}
public enum ePosType { property, bribe, chest, chance, free, toJail }

public enum ePropertyGroup { none, navy, babyBlue, pink, orange, red, yellow, green ,blue, worldGovernment, shipDock}

[CreateAssetMenu(fileName = "New Spot", menuName = "Create Spot")]
public class soSpot : ScriptableObject
{
    public ePos pos;
    public ePosType posType;
    public ePropertyGroup propertyGroup;
    public Color messageColor = new Color(1,1,1,1);
    public string spotName;
    [Header ("Money")]
    public int propertyCost;
    public int housesBuilt;
    public int[] propertyRents = new int[5];
    [Header("Misc")]
    public Sprite propertyArtActive;

}
