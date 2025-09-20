using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class wPlayerInfo : MonoBehaviour
{
    ///<summary>
    /// properties:
    ///     bounty money
    ///     current money
    ///     hp
    ///     player piece art
    ///     current player graphic
    /// behaviors:
    ///     initialize widget
    ///         bounty image & text objects are hidden
    ///         set money to starting amount
    ///         set hp according to player piece
    ///         change player piece art
    ///         change current player graphic color based on player piece
    ///     update money
    ///     update bounty
    ///         show bounty
    ///     update HP
    ///     update Deck
    ///         add cards to grp_PlayerDeck
    ///         subtract cards if maximum reached?
    ///</summary>


    public Image imagePlayerPiece;
    public Image imageCurrentPlayer;
    [Space]
    public Image imageWantedPoster;
    public TMP_Text textPlayerBounty;
    public GameObject grpPlayerBounty;
    [Space]
    public TMP_Text textPlayerMoney;
    public TMP_Text textPlayerHealth;
    public RectTransform grp_PlayerDeck;
    [Space]
    public Animator animator;

    [HideInInspector] public bool isBountyActive;
    private Player thisPlayer;


    public void InitWidget(Player _player)
    {
        thisPlayer = _player;
        ToggleWantedPoster(true);
        textPlayerMoney.text = thisPlayer.playerMoney.ToString();
        textPlayerBounty.text = thisPlayer.playerBounty.ToString();
        textPlayerHealth.text = thisPlayer.playerCurrentHp.ToString();
        imagePlayerPiece.sprite = thisPlayer.so_PlayerPiece.playerPieceArtActive;
        imageCurrentPlayer.color = thisPlayer.so_PlayerPiece.playerPieceColor;
    }

    public void ToggleWantedPoster(bool _state)
    {
        isBountyActive = _state;
        imageWantedPoster.gameObject.SetActive(_state);
        grpPlayerBounty.gameObject.SetActive(_state);
    }

    public void DeactivatePlayerUI()
    {
        imagePlayerPiece.sprite = thisPlayer.so_PlayerPiece.playerPieceArtDeActive;
    }

    public void ToggleCurrentPlayer(bool _state)
    {
        imageCurrentPlayer.gameObject.SetActive(_state);
    }

    public void UIUpdateCurrentPlayer(bool _state)
    {
        animator.SetBool("isCurrentPlayer", _state);
    }

    public void UpdateMoneyOnHand(int _newCash)
    {
        
        textPlayerMoney.text = _newCash.ToString();
    }

    public void UpdateBounty(int _newBounty)
    {
        textPlayerBounty.text = _newBounty.ToString();
    }
}
