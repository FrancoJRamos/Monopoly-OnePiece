using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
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
    public float diceTiming = 0.5f;
    private void Awake()
    {
        Instance = this;
    }

    public int GetDieResultOnBoard()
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
                isDoubles = false;
                StartCoroutine(RollDice(die1, die2));
                return 0;
            }
        }
        Debug.Log("Die results are: "+die1+" , "+die2);
        CanvasManager.Instance.hud.SetRollButton(isDoubles);
        StartCoroutine(RollDice(die1 , die2));
        return die1 + die2;
    }

    public int RoleDiceForCombat()
    {
        int dieResult = Random.Range(1,7);

        StartCoroutine(RollDice(dieResult));
        return dieResult;
    }

    IEnumerator RollDice(int _die1, int _die2)
    {
        AudioManager.Instance.PlayEffect(eEffect.dice);
        yield return new WaitForSeconds(diceTiming);
        CanvasManager.Instance.ShowWidgetDice(_die1, _die2);
    }

    IEnumerator RollDice (int _die1)
    {
        AudioManager.Instance.PlayEffect (eEffect.dice);
        yield return new WaitForSeconds(diceTiming);
        CanvasManager.Instance.ShowWidgetDice(_die1);
    }
    public void ResetDice()
    {
        isDoubles=false;
        doublesCount=0;
    }
}
