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

        SFXManager.Instance.PlayConfirmSound();
        SceneLoader.Instance.LoadScene(eScene.frontEnd);
    }

    public void OnVideoEnd()
    {
        Debug.Log("<color=yellow>Video Finished</color>");
        SceneLoader.Instance.LoadScene(eScene.frontEnd);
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
