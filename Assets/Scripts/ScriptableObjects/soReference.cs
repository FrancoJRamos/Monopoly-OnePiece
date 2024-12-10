using UnityEngine;


public enum eEffect { confirm, cancel, noGo, spendMoney, reverseMountain, dice, worldGovernment, shipDock, inJail, navyTax, dragonTax, chestSpace, chanceSpace,goToJail, sabaodyArchipelago,
                      visitingJail}
public enum eChanceCards { jailFree}
public enum eChestCards { jailFree}
[CreateAssetMenu(fileName ="New Reference",menuName ="Create Reference")]
public class soReference : ScriptableObject
{
    [NamedArray(typeof(ePlayerPiece))] public soPlayerPiece[] playerPieces; //make an array of player pieces, to be initiallized in unity
    [NamedArray(typeof(ePlayerType))] public soPlayerType[] playerTypes;    //make an array of player types, to be initialized in unity
    public Color[] playerColors;                                          //update color from an so array or from the player piece
    [NamedArray(typeof(eEnvironment))] public soEnvironment[] environments;
    [NamedArray(typeof(eGameMusic))] public soGameMusic[] gameMusic;
    [NamedArray(typeof(eEffect))] public AudioClip[] gameEffects;
    [NamedArray(typeof(eChanceCards))] public soPlayerCard[] ChanceCards;
    [NamedArray(typeof(eChestCards))] public soPlayerCard[] ChestCards;

}
