using UnityEngine;

public enum eCardType { player, chance, chest}
public enum eCardEffect { none, outOfJail, statBoost, spotTrap, addTurn}
public enum eCharStats { hp, atk, def, evade}

[CreateAssetMenu(fileName = "New PlayerCard", menuName = "Create PlayerCard")]
public class soPlayerCard : ScriptableObject
{
    [Header("General")]
    public string cardName;
    public eCardType cardType;
    public eCardEffect cardEffect;
    public Sprite cardFront;
    public Sprite cardBack;

    [Header("Stats Augment")]
    [NamedArray(typeof(eCharStats))] public int[] charStatBoost = new int[4];


}
