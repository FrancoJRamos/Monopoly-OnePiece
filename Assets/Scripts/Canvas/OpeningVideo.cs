using UnityEngine;
using UnityEngine.Video;

public class OpeningVideo : MonoBehaviour
{
    //When button is clicked, transition into Front End 

    public VideoPlayer _player;
    private bool videoHasStarted;

    public void OnSkipClicked()
    {
        Debug.Log("<color=yellow>Skip button clicked");

        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.ShowCanvasTitleScreen();
        Destroy(this.gameObject);
    }

    public void OnVideoEnd()
    {
        Debug.Log("<color=yellow>Video Finished</color>");
        CanvasManager.Instance.ShowCanvasTitleScreen();
        Destroy(this.gameObject);
    }

    private void Update()
    {
       

        if (!videoHasStarted && _player.isPlaying) 
        {
            Debug.Log("<color=blue>Video has Started</color>");
            videoHasStarted = true;
        }

        if(videoHasStarted && !_player.isPlaying) 
        {
            OnVideoEnd();
        }
    }
}
