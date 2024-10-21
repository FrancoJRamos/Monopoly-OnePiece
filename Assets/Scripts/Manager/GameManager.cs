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

        
        AudioManager.Instance.volume[(int)eMixers.music] = 1f;      //set volumes array for each mixer to 1
        AudioManager.Instance.volume[(int)eMixers.effects] = 1f;
        PlayerManager.Instance.CreatePlayers();                     //create your players
        CanvasManager.Instance.ShowCanvasTitleScreen();             //load front end1
    }
}
