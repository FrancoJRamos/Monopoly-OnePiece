using UnityEngine;
using UnityEngine.SceneManagement;

public enum eScene { frontEnd, inGame}
public class SceneLoader : MonoBehaviour
{
    //Move in between scenes
    /// <summary>
    /// Current Scene list
    ///     0. Front End
    ///     1. In Game?
    /// </summary>


    public static SceneLoader Instance;

    private void Awake()
    {
        Instance = this;
    }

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
            case eScene.frontEnd:
                CanvasManager.Instance.ShowCanvasOpeningMovie();                                                                //load first canvas
                AudioManager.Instance.currentTrack = GameManager.Instance.so_ref.gameMusic[(int)eGameMusic.title].GameMusic;   //set front end music
                PlayerManager.Instance.CreatePlayers();                                                                        //create your players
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

        SceneManager.LoadScene((int)_scene);
    }
}
