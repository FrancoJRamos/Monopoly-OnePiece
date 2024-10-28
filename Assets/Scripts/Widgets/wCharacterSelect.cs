using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class wCharacterSelect : MonoBehaviour
{
    ///<summary>
    /// properties:
    ///     text child
    ///     image child
    ///     Widget index
    /// behaviors:
    ///     update text & image child on load
    ///     update image child to active on click
    ///     update image child to deactive when a different object is clicked
    ///     set text & image child to semi transparent when found in a dupe check
    /// </summary>
    public Button button_PlayerPiece;
    public Image pieceImage;
    public TMP_Text pieceText;
    public int PieceIndex =0;
    GameManager gm = GameManager.Instance;

    public ePlayerPiece ePlayerPiece;
    //Initialize Widget when created
    public void InitWidget()
    {
        //set wIndex when created in CharacterSelect
        pieceImage.sprite = gm.so_ref.playerPieces[PieceIndex].playerPieceArtDeActive;  //set image using piece reference
        pieceText.text = gm.so_ref.playerPieces[PieceIndex].playerPieceName;            //set text & font size using piece reference
        pieceText.fontSize = gm.so_ref.playerPieces[PieceIndex].playerPieceNameFontSize;
        ePlayerPiece = gm.so_ref.playerPieces[PieceIndex].playerPiece;
    }

    public void DeactivateWidget()
    {
        button_PlayerPiece.interactable = false;            //set interactability to false
        pieceImage.color = new Color(1f,1f, 1f, 0.5f);      //reduce image opacity
        Color currentColor = pieceText.color;               //reduce text opacity
        pieceText.color = new Color(currentColor.r, currentColor.g, currentColor.b, 0.5f);
    }

    public void SetCharacterActive()
    {
        if (CharacterSelect.Instance.isPlaying) 
        {
            for (int i = 0; i < gm.so_ref.playerPieces.Length; i++)
            {
                CharacterSelect.Instance.Characters[i].SetCharacterDeActive();
            }

            AudioManager.Instance.PlayEffect(eEffect.confirm);
            pieceImage.sprite = gm.so_ref.playerPieces[PieceIndex].playerPieceArtActive;    //set art to active using piece reference & widget index

            if (this.GetComponentInChildren<Outline>()) //set outline color using CharacterSelect reference
            {
                //Debug.Log("Outline fount 2");
                this.GetComponentInChildren<Outline>().effectColor = CharacterSelect.Instance.activeOutline;
            }

            CharacterSelect.Instance.UpdateCanvas(PieceIndex);      //tell character select to update the values of UI Elements
            CharacterSelect.Instance.selectedPieceIndex = PieceIndex;    //set the index to pass in character select to the player class

            CharacterSelect.Instance.button_Confirm.interactable = true;
        }
        
    }

    public void SetCharacterDeActive()
    {
        pieceImage.sprite = gm.so_ref.playerPieces[PieceIndex].playerPieceArtDeActive;      //set art to default using piece reference & widget index
        //set outline color to black
        this.GetComponentInChildren<Outline>().effectColor = Color.black;
    }
}
