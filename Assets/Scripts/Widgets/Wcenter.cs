using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Wcenter : MonoBehaviour
{
    public Image messageImage;
    public TMP_Text messageText;

    protected soSpot so_spot;
    protected Player player;

    public virtual void InitWidget(soSpot _soSpot)
    {
        PlayerManager pm = PlayerManager.Instance;
        so_spot = _soSpot;
        player = pm.players[pm.curPlayer];
        messageImage.sprite = _soSpot.spotArt;
        CanvasManager.Instance.hud.bottomPanel.SetActive(false);
    }

    public virtual void OnManageClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public virtual void OnTradeClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public virtual void DestroySelf()
    {
        EvaluateEndTurn();
        Destroy(this.gameObject);
    }

    public void OnPassClicked()
    {
        DestroySelf();
    }

    public void EvaluateEndTurn()
    {
        //from CanvasMgr, set roll dice active based on bool tracking if a double is rolled
        //transition the bottom panel into view

        CanvasManager.Instance.hud.bottomPanel.SetActive(true);
    }
}
