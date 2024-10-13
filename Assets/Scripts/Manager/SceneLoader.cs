using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    //Move in between scenes
    /// <summary>
    /// Current Scene list
    ///     0. Opening Trailer
    ///     1. Front End
    ///     2. In Game?
    /// </summary>


    public static SceneLoader Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void LoadFrontEnd()
    {
        //SceneManager.
        Debug.Log("<color=yellow>Load Front End</color>");
        SceneManager.LoadScene("FrontEnd");
    }

    public void LoadOpeningVideo()
    {
        Debug.Log("<color=yellow>Load Opening Video</color>");
        SceneManager.LoadScene("OpeningVideo");
    }

    public void LoadInGame()
    {
        Debug.Log("<color=yellow>Load InGame</color>");
        SceneManager.LoadScene("InGame");
    }
}
