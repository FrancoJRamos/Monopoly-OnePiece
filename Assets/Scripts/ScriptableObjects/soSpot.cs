using UnityEngine;

public enum eSpots { ReverseMountain, WhiskeyPeak, CommChest1, LittleGarden, MarineBribe, MarineBaseG8, DrumIsland, Chance1, Alabasta, Jaya, ImpelDown_Visiting, Skypiea,
                     ShipDockParadise, LongRingLongLand, Water7, EniesLobby, MechaIsland, CommChest2, LittleEastBlue, ThrillerBark, SabaodyArchipelago, FishmanIsland,
                     Chance2, GreenBit, Dressrosa, PunkHazard, BuggyDeliveries, Fullalead, ShipDockNewWorld, WholeCake, MaryGeouise, Zou, Wano, CommChest3, Onigashima,
                     Egghead, Chance3, Elbaph, CelstialBribe, Lodestar}

[CreateAssetMenu(fileName = "New Spot", menuName = "Create Spot")]
public class soSpot : ScriptableObject
{
    public eSpots spotType;
    public string spotName;
    [Header ("Money")]
    public int spotCost;
    public int spotHousesBuilt;
    public int[] spotRent = new int[5];
    [Header("Misc")]
    public Sprite spotArt;

}
