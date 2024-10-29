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
        MessageInfo info = new MessageInfo(this.gameObject, nameof(SaveAndQuit), 
            "Save and Exit?", 
            "Are you sure you want to save and exit the game?", 
            "Yes", "No");
        CanvasManager.ShowCanvasMessage(info);
    }

    public void OnAbandonClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        MessageInfo info = new MessageInfo(this.gameObject, nameof(Abandon),
            "Abandon?",
            "Are you sure you want to abandon the game? <br> Progress will not be saved.",
            "Yes", "No");
        CanvasManager.ShowCanvasMessage(info);
    }

    public void OnResumeClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.cancel);
        hud.gameObject.SetActive(true);
        Destroy(this.gameObject);
    }

    public void SaveAndQuit()
    {
        SceneLoader.Instance.LoadScene(eScene.frontEnd);
    }

    public void Abandon()
    {
        SceneLoader.Instance.LoadScene(eScene.frontEnd);
    }
}
