using UnityEngine;

public enum ePlayerPiece { Buggy, Shanks, Teach, Luffy, Charlotte, Kaido, Edward, Roger, terminator }
[CreateAssetMenu(fileName ="New PlayerPiece", menuName ="Create PlayerPiece")]
public class soPlayerPiece : ScriptableObject
{
    public ePlayerPiece playerPiece;
    public string playerPieceName;
    public int playerPieceNameFontSize;
    public Sprite playerPieceArtActive;                                         //selected player piece art
    public Sprite playerPieceArtDeActive;                                       //unselected art (character select)
    public Sprite playerPieceFlag;
    public Sprite playerPiecePortrait;                                          //bg art for player piece (character select)
    public string playerPieceDescriptionHeader;                                       //bio for player piece(character select)
    public string playerPieceDescriptionBody;
    public int playerPieceHP, playerPieceATK, playerPieceDEF, playerPieceEvade; //values for piece stats(character select)
    //put player deck here
    public GameObject playerPieceModel;
    public AudioClip playerPieceAdvantageTheme;
    public AudioClip playerPieceVoiceSelected;
    public Color playerPieceColor;
}
