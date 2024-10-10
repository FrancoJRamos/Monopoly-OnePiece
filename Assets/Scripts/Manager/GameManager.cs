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

        //set volume to 1
        //create your players
        PlayerManager.Instance.CreatePlayers();
        //load front end1
        CanvasManager.Instance.ShowCanvasFrontEnd();
    }
}
