using UnityEngine;

public class DataManager : MonoBehaviour
{
    //store option values that can be changed by the user

    public static DataManager Instance;

    public eEnvironment currentEnvironment = (eEnvironment)3;
    public int currentDice = 3;
    public int currentDifficulty = 2;
    public int inGameMusicIndex = 0;

    public int startingMoney = 15000;
    public int moneyOnGo = 2000;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("<color=yellow>Destroy New DataManager</color>");
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}
