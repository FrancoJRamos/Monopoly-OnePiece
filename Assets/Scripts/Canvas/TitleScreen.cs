using UnityEngine;
using UnityEngine.Video;

public class TitleScreen : MonoBehaviour
{
    [SerializeField]private float idleTimer=20f;
    [HideInInspector]public VideoPlayer thisVideo;

    private void Start()
    {
        Invoke(nameof(GoToOpeningMovie), idleTimer);

        if (!AudioManager.Instance.BGM.isPlaying)
        {
            AudioManager.Instance.BGM.Play();
        }
    }

    public void OnStartClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.ShowCanvasFrontEnd();
        Destroy(this.gameObject);
    }

    private void GoToOpeningMovie()
    {
        Debug.Log("<color=yellow>Load Opening Movie</color>");
        SceneLoader.Instance.LoadScene(eScene.openingMovie);
        AudioManager.Instance.BGM.Stop();
        Destroy(this.gameObject);
    }
}
