using UnityEngine;

public class Board : MonoBehaviour
{
    public static Board Instance;

    [NamedArray(typeof(eSpots))]public Spot[] spots;

    private void Awake()
    {
        Instance = this;
    }
}
