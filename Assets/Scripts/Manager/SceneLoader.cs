using UnityEngine;
using UnityEngine.SceneManagement;

public enum eScene { openingVideo, frontEnd, inGame}
public class SceneLoader : MonoBehaviour
{
    //Move in between scenes
    /// <summary>
    /// Current Scene list
    ///     0. Opening Video
    ///     1. Front End
    ///     2. In Game?
    /// </summary>


    public static SceneLoader Instance;

    private void Awake()
    {
        Instance = this;
    }

    //public void LoadFrontEnd()
    //{
    //    //SceneManager.
    //    Debug.Log("<color=yellow>Load Front End</color>");
    //    SceneManager.LoadScene("FrontEnd");
    //}

    //public void LoadOpeningVideo()
    //{
    //    Debug.Log("<color=yellow>Load Opening Video</color>");
    //    SceneManager.LoadScene("OpeningVideo");
    //}

    //public void LoadInGame()
    //{
    //    Debug.Log("<color=yellow>Load InGame</color>");
    //    SceneManager.LoadScene("InGame");
    //}

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene _scene, LoadSceneMode _mode)
    {
        Debug.Log("<color=yellow>Scene Loaded: " + _scene.name + "</color>");

        switch ((eScene)_scene.buildIndex)
        {
            case eScene.openingVideo:
                break;
            case eScene.frontEnd:
                CanvasManager.Instance.ShowCanvasTitleScreen();                             //load first canvas
                AudioManager.Instance.currentTrack = GameManager.Instance.so_ref.gameMusic[(int)eGameMusic.title].GameMusic;   //set front end music
                PlayerManager.Instance.CreatePlayers();                                     //create your players
                break;
            case eScene.inGame:
                //Put In Game Commands Here
                //Set Correct Sound Source for ingame music
                break;
            default:
                break;
        }
    }

    public void LoadScene (eScene _scene)
    {
        Debug.Log("<color=yellow>Load Scene: " + _scene + "</color>");

        if(_scene == eScene.openingVideo && AudioManager.Instance)
        {
            AudioManager.Instance.BGM.Stop();
        }
        if(_scene == eScene.frontEnd && AudioManager.Instance)
        {
            AudioManager.Instance.BGM.Play();
        }

        SceneManager.LoadScene((int)_scene);
    }
}
