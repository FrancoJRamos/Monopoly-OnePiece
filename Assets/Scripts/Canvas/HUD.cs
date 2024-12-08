using UnityEditor.IMGUI.Controls;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private RectTransform grp_PlayerInfo;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private GameObject buttonRoll;
    [SerializeField] private GameObject buttonEndTurn;
    [SerializeField] private GameObject grpTurnButtons;
    [SerializeField] private GameObject buttonConcede;
    public GameObject bottomPanel;
    public RectTransform panelCenter;

    public void InitCanvas()
    {
        Debug.Log("<color=yellow>Spawn HUD Canvas</color>");
        //spawn widgets according to value in max players
        for (int i = 0; i < PlayerManager.maxPlayers; i++)
        {
            if (PlayerManager.Instance.players[i].so_PlayerType.playerType != ePlayerType.none)
            {
                wPlayerInfo _wInfo = Instantiate(Resources.Load("Widgets/" + "wPlayerInfo") as GameObject, grp_PlayerInfo).GetComponent<wPlayerInfo>();
                PlayerManager.Instance.players[i].SetPlayerInfo(_wInfo);
                _wInfo.InitWidget(PlayerManager.Instance.players[i]);
            }
        }
        SetConcedeButton(false);
    }

    public void SetRollButton(bool _state)
    {
        
        //Debug.Log("set roll button called");
        buttonRoll.SetActive(_state);
        buttonEndTurn.SetActive(!_state);
        //TODO: turn bottom panel off here, after all spot types are taken care of
    }

    public void ActivateTurnButtons(bool _state) 
    {
        grpTurnButtons.SetActive(_state);
    }

    public void SetConcedeButton(bool _state)
    {
        Debug.Log("<color=orange>set concede called</color>");
        buttonConcede.SetActive(_state);
        grpTurnButtons.SetActive(!_state);
    }

    public void OnRollClicked()
    {
        Player curPlayer = PlayerManager.Instance.players[PlayerManager.Instance.curPlayerIndex];
        //AudioManager.Instance.PlayEffect(eEffect.confirm);
        int diceRoll = DiceManager.Instance.GetDieResult();
        curPlayer.MovePlayer(diceRoll);
        CanvasManager.Instance.hud.bottomPanel.SetActive(false);
        //maybe an invoke, waiting to change camera, for when dice animation plays
        CameraManager.Instance.SetCurrentCamera(eCameraPositions.center, curPlayer.playerPiece.transform);
    }

    public void OnEndTurnClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        PlayerManager.Instance.AdvanceCurPlayer();
        SetRollButton(true);
    }

    public void OnConcedeClicked()
    {
        Player curPlayer = PlayerManager.Instance.players[PlayerManager.Instance.curPlayerIndex];
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        curPlayer.isInPlay=false;
        curPlayer.thisPlayerInfo.DeactivatePlayerUI();
        PlayerManager.Instance.AdvanceCurPlayer();
        SetConcedeButton(false);
    }

    public void OnTradeClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnManageClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        ChangeCanvasAlpha(0f);
        CanvasManager.Instance.ShowCanvasManage();
    }

    public void OnPowerClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnLogClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnPauseClicked() 
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.ShowCanvasPause(this);
        ChangeCanvasAlpha(0f);
    }

    public void ChangeCanvasAlpha(float _value)
    {
        canvasGroup.alpha = _value;
    }
}
