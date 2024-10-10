using UnityEngine;

public class CharacterSelect : MonoBehaviour
{
    public void OnConfirmClicked()
    {
        //update the player piece value for the selected player
        Destroy(this.gameObject);
    }

    public void OnCancelClicked()
    {
        Debug.Log("<color=orange>Cancel Clicked");
        Destroy(this.gameObject);
    }

    public void OnPlayerPieceClicked()
    {
        Debug.Log("<color=yellow>Player Piece(Character Select) Clicked");
    }
}
