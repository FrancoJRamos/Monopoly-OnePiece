using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public soReference so_ref;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        Debug.Log("Starting Game...");

        //set volume to 1
        //create your players
        PlayerManager.instance.CreatePlayers();
        //load front end1
        CanvasManager.instance.ShowCanvasFrontEnd();
    }
}
