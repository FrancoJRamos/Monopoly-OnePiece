using UnityEngine;

public class FrontEnd : MonoBehaviour
{
    /// <summary>
    /// Load up different screens based on what button is clicked
    /// Go to the Opening Movie Scene when the player has been idle on the front end screen for 'x' seconds
    /// </summary>
    /// 

    private float idleTimer;

    public void OnPlayNowClicked()
    {
        Debug.Log("<color=yellow>Play Now (FrontEnd) Clicked!</color>");
        CanvasManager.Instance.ShowCanvasSetup();
    }

    public void OnOptionsClicked()
    {
        Debug.Log("<color=yellow>Play Now (FrontEnd) Clicked!</color>");
        CanvasManager.Instance.ShowCanvasOptions();
    }

    public void OnGoBackClicked()
    {
        Debug.Log("<color=yellow>Go Back Clicked</color>");
        CanvasManager.Instance.ShowCanvasTitleScreen();
        Destroy(this.gameObject);
    }

    //increase the idle timer while on the front end screen
    //stop increasing when a new screen is loaded
    //reset timer to zero when going back to the front end screen (address the bug where front end goes ontop of setup)
}
