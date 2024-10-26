using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public void InitCanvas()
    {
        Debug.Log("<color=yellow>Spawn HUD Canvas</color>");
        //spawn widgets according to value in max players
    }

    public void OnRollClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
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
        CanvasManager.Instance.ShowCanvasPause(this);
        gameObject.SetActive(false);
    }
}
