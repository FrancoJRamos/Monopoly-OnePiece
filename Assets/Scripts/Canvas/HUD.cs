using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private RectTransform grp_PlayerInfo;
    [SerializeField] private CanvasGroup canvasGroup;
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


    }

    public void OnRollClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        PlayerManager.Instance.LookForNextPlayer();
    }

    public void OnTradeClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnManageClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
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
