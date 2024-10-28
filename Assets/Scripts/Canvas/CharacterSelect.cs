using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelect : MonoBehaviour
{
    /// <summary>
    /// properties:
    ///     UI Description
    ///         Title Text
    ///         Descritption Text
    ///     UI Stats
    ///         HP, ATK, DEF, EVADE (all text)
    ///     UI Deck
    ///         TBD
    ///     UI Flag
    ///         image
    ///     current Player
    /// behaviors:
    ///     initiallize the characters to select when loaded
    ///     update all UI elements when a character is clicked
    ///     Send the currently selected character/piece into setup when confirm is clicked
    /// </summary>

    public static CharacterSelect Instance;

    public RectTransform grp_CharacterSelect;
    public Color activeOutline = Color.yellow;
    public wCharacterSelect[] Characters;

    [HideInInspector]public wSetup _wSetup;

    public Button button_Confirm;

    [SerializeField] private TMP_Text uiEpithet;
    [SerializeField] private TMP_Text uiDescription;
    [SerializeField] private TMP_Text uiHP;
    [SerializeField] private TMP_Text uiATK;
    [SerializeField] private TMP_Text uiDEF;
    [SerializeField] private TMP_Text uiEVADE;
    [SerializeField] private Image uiFlag;

    [HideInInspector] public int selectedPieceIndex;

    PlayerManager _PlayerManager;
    ePlayerPiece incomingPlayerPiece;

    [Space]
    [SerializeField] private Animator animator;
    [SerializeField] private float confirmTimer = 0.5f;

    [HideInInspector]public bool isPlaying;

    private void Awake()
    {
        Instance = this;
        Characters = new wCharacterSelect[GameManager.Instance.so_ref.playerPieces.Length];
        isPlaying = true;
        
    }

    public void InitCanvas(int incomingPieceIndex)
    {

        _PlayerManager = PlayerManager.Instance.WritePlayerManager();

        button_Confirm.interactable = false;

        for (int i = 0; i < GameManager.Instance.so_ref.playerPieces.Length; i++)       //spawn all player character widgets
        {
            wCharacterSelect _Character = Instantiate(Resources.Load("Widgets/" + "wCharacterSelect") as GameObject, grp_CharacterSelect).GetComponent<wCharacterSelect>();
            if (_Character)
            {
                _Character.PieceIndex = i;
                _Character.InitWidget();
                Characters[_Character.PieceIndex] = _Character;
            }
            else
            {
                Debug.Log("Character instance not found");
            }
        }

        DeactivateSelectedCharacters();             //make a widget deactive if its already used by an active player

        UpdateCanvas(incomingPieceIndex);
    }

    public void DeactivateSelectedCharacters()
    {
        foreach (Player p in _PlayerManager.players)
        {
            
            if (p.so_PlayerType.playerType != ePlayerType.none)
            {
                //Debug.Log("Character: " + p.so_PlayerPiece.playerPiece + " already selected");
                foreach (wCharacterSelect c in Characters)
                {
                    if (p.so_PlayerPiece.playerPiece == c.ePlayerPiece)
                    {
                        c.DeactivateWidget();
                    }
                }
            }
        }
    }

    public void UpdateCanvas(int _index)
    {
        GameManager gm = GameManager.Instance;
        //Debug.Log("<color=yellow>UpdateCanvas Called with ["+ gm.so_ref.playerPieces[_index].playerPiece + "]</color>");
        
        uiEpithet.text = gm.so_ref.playerPieces[_index].playerPieceDescriptionHeader;       //change ui description
        uiDescription.text = gm.so_ref.playerPieces[_index].playerPieceDescriptionBody;
        
        uiHP.text = gm.so_ref.playerPieces[_index].playerPieceHP.ToString();            //change ui stats
        uiATK.text = gm.so_ref.playerPieces[_index].playerPieceATK.ToString();
        uiDEF.text = gm.so_ref.playerPieces[_index].playerPieceDEF.ToString();
        uiEVADE.text = gm.so_ref.playerPieces[_index].playerPieceEvade.ToString();
        
        //change ui deck

        uiFlag.sprite = gm.so_ref.playerPieces[_index].playerPieceFlag;     //change ui flag
    }

    public void OnConfirmClicked()
    {
        if (isPlaying) 
        {
            Debug.Log("<color=yellow>Confirm(Character Select) Clicked");
            //_wSetup.thisPlayer.SetPlayerPiece(selectedIndex);
            _wSetup.OnPieceSelected(selectedPieceIndex);                //update the player piece value for the selected player
            _wSetup.SetColor();
            AudioManager.Instance.PlayEffect(eEffect.confirm);
            //play voice line
            //invoke a destory after x seconds
            AudioManager.Instance.PlayVoice((ePlayerPiece)selectedPieceIndex, eVoiceType.selected);
            isPlaying = false;
            animator.SetBool("CharacterSelected", true);
            Invoke(nameof(DestroySelf), confirmTimer);
        }
        
    }

    private void DestroySelf()
    {
        Destroy(this.gameObject);
    }

    public void OnCancelClicked()
    {
        if (isPlaying)
        {
            Debug.Log("<color=yellow>Cancel Clicked");
            AudioManager.Instance.PlayEffect(eEffect.cancel);
            Destroy(this.gameObject);
        }
    }

    public void StoreIncomingWidget(wSetup _Widget)
    {
        _wSetup = _Widget;
        //set the character with the matching player piece index to active
    }

    public void StoreIncomingPiece (ePlayerPiece _Piece)
    {
        incomingPlayerPiece = _Piece;
    }


}
