using UnityEngine;

public class DiceManager : MonoBehaviour
{
    
    public static DiceManager Instance;
    [Header("Default")]
    public bool isDoubles;
    public int doublesCount;
    [Header("Debug")]
    [SerializeField] bool areDiceLoaded;
    [SerializeField] int loadedDie1;
    [SerializeField] int loadedDie2;
    private void Awake()
    {
        Instance = this;
    }

    public int GetDieResult()
    {
        int die1 = Random.Range(1,7);
        int die2 = Random.Range(1, 7);
        isDoubles = false;

        if (areDiceLoaded)
        {
            die1 = loadedDie1;
            die2 = loadedDie2;
        }
        if (die1 == die2)
        {
            Debug.Log("<color=orange>Doubles found!");
            isDoubles = true;
            doublesCount++;

            if (doublesCount >= 3)
            {
                Debug.Log("<color=orange>too many doubles</color>");
                CanvasManager.Instance.hud.SetRollButton(false);
                return 0;
            }
        }
        Debug.Log("Die results are: "+die1+" , "+die2);
        CanvasManager.Instance.hud.SetRollButton(isDoubles);
        return die1 + die2;
    }

    public void ResetDice()
    {
        isDoubles=false;
        doublesCount=0;
    }
}
