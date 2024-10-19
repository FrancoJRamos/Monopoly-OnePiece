using UnityEngine;

public class DataManager : MonoBehaviour
{
    //store option values that can be changed by the user

    public static DataManager Instance;

    public eEnvironment currentEnvironment = (eEnvironment)3;
    public int currentDice = 3;

    private void Awake()
    {
        Instance = this;
    }
}
