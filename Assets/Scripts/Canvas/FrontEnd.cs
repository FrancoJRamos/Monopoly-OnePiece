using UnityEngine;

public class FrontEnd : MonoBehaviour
{

    public void OnPlayNowClicked()
    {
        Debug.Log("<color=yellow>Play Now Clicked!</color>");
        CanvasManager.Instance.ShowCanvasSetup();
    }
}
