using UnityEngine;

public enum ePlayerType { none, human, ai, terminator }
[CreateAssetMenu(fileName ="New PlayerType", menuName ="Create PlayerType")]
public class soPlayerType : ScriptableObject
{
    ///<summary>
    ///access a player type (enum) and display its name, and its art
    ///</summary>

    public ePlayerType playerType;
    public string playerTypeName;
    public Sprite playerTypeArt;
}
