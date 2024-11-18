using UnityEngine;

public class Board : MonoBehaviour
{
    public static Board Instance;

    [NamedArray(typeof(ePos))]public Spot[] spots;

    public Sprite defaultBoardSprite;

    private void Awake()
    {
        Instance = this;
    }
}
