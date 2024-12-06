using UnityEngine;

[System.Serializable]
public class WriteHR
{
    public int startingMoney;
    public int goMoney;
    public int bailMoney;
    public int jailTurns;

    public int startingMoneyHR;
    public int goMoneyHR;
    public int bailMoneyHR;
    public int jailTurnsHR;

    public WriteHR(int _startingMoney, int _goMoney, int _bailMoney, int _jailTurns,
        int _startingMoneyHR, int _goMoneyHR, int _bailMoneyHR, int _jailTurnsHR)
    {
        startingMoney = _startingMoney;
        goMoney = _goMoney;
        bailMoney = _bailMoney;
        jailTurns = _jailTurns;
        startingMoneyHR = _startingMoneyHR;
        goMoneyHR = _goMoneyHR;
        bailMoneyHR = _bailMoneyHR;
        jailTurnsHR = _jailTurnsHR;
    }
}

public class DataManager : MonoBehaviour
{
    //store option values that can be changed by the user

    public static DataManager Instance;
    

    [Header("Player Settings")]
    public eEnvironment currentEnvironment = (eEnvironment)3;
    public int currentDice = 3;
    public int currentDifficulty = 2;
    public int inGameMusicIndex = 0;

    [Header("House Rules")]
    public int startingMoney = 15000;
    public int goMoney = 2000;
    public int bailMoney = 500;
    public int jailTurns = 3;

    public  int startingMoneyHR = 0;
    private int goMoneyHR = 0;
    private int bailMoneyHR = 0;
    private int jailTurnsHR = 0;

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

    

    public void UpdateFromHR(WriteHR _writeHR)
    {
        startingMoney = _writeHR.startingMoney;
        goMoney = _writeHR.goMoney;
        bailMoney = _writeHR.bailMoney;
        jailTurns = _writeHR.jailTurns;

        startingMoneyHR = _writeHR.startingMoneyHR;
        goMoneyHR = _writeHR.goMoneyHR;
        bailMoneyHR = _writeHR.bailMoneyHR;
        jailTurnsHR = _writeHR.jailTurnsHR;
    }

    public int[] GetHRIndex()
    {
        int[] indexes = { startingMoneyHR, goMoneyHR, bailMoneyHR, jailTurnsHR};
        return indexes;
    }
}
