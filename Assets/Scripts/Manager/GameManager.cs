using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public soReference so_ref;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Debug.Log("Starting Game...");

        //set volumes array for each mixer to 1
        AudioManager.Instance.volume[(int)eMixers.music] = 1f;
        //create your players
        PlayerManager.Instance.CreatePlayers();
        //load front end1
        CanvasManager.Instance.ShowCanvasTitleScreen();
    }
}
