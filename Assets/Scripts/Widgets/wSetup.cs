using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class wSetup : MonoBehaviour
{
    ///<summary>
    /// update a widget's assets when its spawned
    ///     piece, type & color?
    /// update a widget's assets when its associated type is clicked
    ///     hide group buttons when type is none & show add player button
    ///     hide add player button when type is not none and show group buttons
    /// go to character select when playerpiece is clicked
    ///</summary>

    public GameObject button_AddPlayer, grp_PlayerSetup;
    [Tooltip("Drag the objects that need to change with player color here")]
    [SerializeField] private Image[] buttons;
    [Space]
    [SerializeField] private Image pieceImage;
    [SerializeField] private TMP_Text pieceText;
    [SerializeField] private Image typeImage;
    [SerializeField] private TMP_Text typeText;

    public Player thisPlayer;
    public ePlayerPiece thisPlayerPiece;

    public void InitWidget (Player _player)
    {
        thisPlayer = _player;

        //update button assets
        ShowButton();
        //update color
        SetColor();
    }

    public void OnPieceClicked()
    {
        Debug.Log("<color=yellow>Player Piece(wSetup) clicked</color>");

        SFXManager.Instance.PlayConfirmSound();
        CanvasManager.Instance.ShowCanvasCharacterSelect((int)thisPlayer.so_PlayerPiece.playerPiece);
        CharacterSelect.Instance.StoreIncomingWidget(this);
        //thisPlayerPiece = thisPlayer.so_PlayerPiece.playerPiece;
        
        
        //code block from base monopoly to cyclet through player pieces
        /*
        thisPlayer.IncrementPlayerPiece();
        ShowButton();
        if (PlayerManager.Instance.CheckForDupePieces(thisPlayer.playerIndex))
        {
            OnPieceClicked();
        }
        */
    }

    public void OnPieceSelected(int _index)
    {
        //coming from character select to update setup screen
        thisPlayer.SetPlayerPiece(_index);
        ShowButton();
    }

    public void OnTypeClicked()
    {
        thisPlayer.IncrementPlayerType();
        ShowButton();
        SFXManager.Instance.PlayConfirmSound();
        GetComponentInParent<Setup>().CheckForPlayButton();
        if (PlayerManager.Instance.CheckForDupePieces(thisPlayer.playerIndex))
        {
            OnPieceClicked();
        }
    }

    public void SetColor()
    {
        foreach (Image i in buttons)
        {
            i.color = thisPlayer.playerColor;
        }
    }
    public void ShowButton()
    {
        pieceImage.sprite = thisPlayer.so_PlayerPiece.playerPieceArtActive;
        pieceText.text = thisPlayer.so_PlayerPiece.playerPieceName;
        typeImage.sprite = thisPlayer.so_PlayerType.playerTypeArt;
        typeText.text = thisPlayer.so_PlayerType.playerTypeName;
        pieceText.fontSize = thisPlayer.so_PlayerPiece.playerPieceNameFontSize;

        if(thisPlayer.so_PlayerType.playerType == ePlayerType.none)
        {
            button_AddPlayer.SetActive(true);
            grp_PlayerSetup.SetActive(false);
        }
        else
        {
            button_AddPlayer.SetActive(false);
            grp_PlayerSetup.SetActive(true);
        }
    }


}
