using UnityEngine;
using UnityEngine.SceneManagement;

public enum eScene { openingMovie, frontEnd, inGame}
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
            case eScene.openingMovie:
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.BGM.Stop();
                    
                }
                break;
            case eScene.frontEnd:
                CanvasManager.Instance.ShowCanvasTitleScreen();         //load first canvas
                AudioManager.Instance.LoadFrontEndTrack();              //set front end music
                if(!PlayerManager.Instance.arePlayersCreated)
                {
                    PlayerManager.Instance.CreatePlayers();             //create your players
                }
                //if (!GameManager.Instance.hasGameStarted)
                //{
                //    DataManager.Instance.ResetHouseRules();
                //}
                break;
            case eScene.inGame:
                AudioManager.Instance.LoadInGameTrack();    //Set Correct Sound Source for ingame music
                PlayerManager.Instance.CreatePieces();
                CanvasManager.Instance.ShowCanvasHUD();
                PlayerManager.Instance.LookForFirstPlayer();
                CameraManager.Instance.SetCurrentCamera(eCameraPositions.main);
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
