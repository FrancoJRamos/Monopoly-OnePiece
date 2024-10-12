using UnityEngine;

public class FrontEnd : MonoBehaviour
{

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
}
