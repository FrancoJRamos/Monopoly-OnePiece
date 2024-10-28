using UnityEngine;

public class Pause : MonoBehaviour
{
    public HUD hud;
    Animator animator;

    public void OnOptionsClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.ShowCanvasOptions();
    }

    public void OnHelpClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.ShowCanvasHelpAndAbout();
    }

    public void OnHouseRules()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnSaveAndExitClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.ShowWidgetMessage("SAVE & QUIT", "DO YOU WANT TO SAVE AND QUIT?", GetComponent<RectTransform>());
    }

    public void OnAbandonClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.ShowWidgetMessage("ABANDON GAME", "DO YOU WANT TO QUIT?", this.gameObject.GetComponent<RectTransform>());
    }

    public void OnResumeClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.cancel);
        hud.gameObject.SetActive(true);
        Destroy(this.gameObject);
    }
}
