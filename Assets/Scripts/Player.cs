using UnityEngine;

public class Player : MonoBehaviour
{
    ///<summary>
    /// hold information needed for a player
    ///     for Front End:
    ///         index value
    ///         name
    ///         player type
    ///         player piece
    ///         color
    ///</summary>

    [Header("Front End")]
    public int playerIndex;
    public string playerName;
    public soPlayerType so_PlayerType; //set none as default value
    public soPlayerPiece so_PlayerPiece;
    public Color playerColor;
    
    private wPlayerInfo thisPlayerInfo; // use as shortcut to update HUD from Player Manager when in InGame Scene
    [HideInInspector] public int playerMoney;
    [HideInInspector] public int playerBounty;
    [HideInInspector] public bool isPlayerBountyActive = false;

    public void IncrementPlayerPiece()
    {
        ePlayerPiece piece = so_PlayerPiece.playerPiece;
        piece++;
        if(piece == ePlayerPiece.terminator)
        {
            piece = 0;
        }
        so_PlayerPiece = GameManager.Instance.so_ref.playerPieces[(int)piece];  //store the type of player piece into so_PlayerPiece
    }

    public void IncrementPlayerType()
    {
        ePlayerType type = so_PlayerType.playerType;
        type++;
        if(type == ePlayerType.terminator)
        {
            type = 0;
        }
        so_PlayerType = GameManager.Instance.so_ref.playerTypes[(int)type];
    }

    public void SetPlayerPiece(int _index)
    {
        so_PlayerPiece = GameManager.Instance.so_ref.playerPieces[_index];
    }

    public void SetPlayerInfo(wPlayerInfo _Info)
    {
        thisPlayerInfo = _Info;
    }
}
