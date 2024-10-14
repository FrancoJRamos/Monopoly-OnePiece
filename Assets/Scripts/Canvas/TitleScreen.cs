using UnityEngine;

public class TitleScreen : MonoBehaviour
{
    [SerializeField]private float idleTimer=20f;
    public void OnStartClicked()
    {
        CanvasManager.Instance.ShowCanvasFrontEnd();
        Destroy(this.gameObject);
    }

    private void Start()
    {
        Invoke(nameof(GoToOpeningMovie), idleTimer);
    }

    private void GoToOpeningMovie()
    {
        Debug.Log("<color=yellow>Load Opening Movie</color>");
        SceneLoader.Instance.LoadOpeningVideo();
    }
}
