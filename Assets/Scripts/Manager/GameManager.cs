using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public soReference so_ref;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Debug.Log("<color=yellow>Destroy New GameManager</color>");
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    private void Start()
    {
        Debug.Log("Starting Game...");
        //TODO
        //show loading screen ... get scripts ready, go to opening movie


    }
}
