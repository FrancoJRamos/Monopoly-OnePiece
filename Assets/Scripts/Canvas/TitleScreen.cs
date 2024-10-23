using UnityEngine;
using UnityEngine.Video;

public class TitleScreen : MonoBehaviour
{
    [SerializeField]private float idleTimer=20f;
    [HideInInspector]public VideoPlayer thisVideo;

    private void Start()
    {
        Invoke(nameof(GoToOpeningMovie), idleTimer);
        
    }

    public void OnStartClicked()
    {
        SFXManager.Instance.PlayConfirmSound();
        CanvasManager.Instance.ShowCanvasFrontEnd();
        Destroy(this.gameObject);
    }

    private void GoToOpeningMovie()
    {
        Debug.Log("<color=yellow>Load Opening Movie</color>");
        SceneLoader.Instance.LoadScene(eScene.openingVideo);
    }
}
