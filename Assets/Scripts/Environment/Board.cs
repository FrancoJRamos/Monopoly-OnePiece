using UnityEngine;

public class Board : MonoBehaviour
{
    public static Board Instance;

    [NamedArray(typeof(ePos))]public Spot[] spots;

    private void Awake()
    {
        Instance = this;
    }
}
