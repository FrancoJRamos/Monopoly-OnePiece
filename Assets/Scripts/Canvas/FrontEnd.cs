using UnityEngine;

public class FrontEnd : MonoBehaviour
{
    /// <summary>
    /// Load up different screens based on what button is clicked (play now/ options/ help & about)
    /// Go back to the title screen scene with a button
    /// </summary>
    /// 

    private float idleTimer;

    public void OnPlayNowClicked()
    {
        Debug.Log("<color=yellow>Play Now (FrontEnd) Clicked!</color>");

        SFXManager.Instance.PlayConfirmSound();
        CanvasManager.Instance.ShowCanvasSetup();
    }

    public void OnOptionsClicked()
    {
        Debug.Log("<color=yellow>Play Now (FrontEnd) Clicked!</color>");

        SFXManager.Instance.PlayConfirmSound();
        CanvasManager.Instance.ShowCanvasOptions();
    }

    public void OnGoBackClicked()
    {
        Debug.Log("<color=yellow>Go Back Clicked</color>");

        SFXManager.Instance.PlayCancelSound();
        CanvasManager.Instance.ShowCanvasTitleScreen();
        Destroy(this.gameObject);
    }

}
