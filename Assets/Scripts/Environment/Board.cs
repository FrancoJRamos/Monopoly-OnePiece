using UnityEngine;

public class Board : MonoBehaviour
{
    public static Board Instance;

    [NamedArray(typeof(ePos))]public Spot[] spots;

    public Sprite defaultBoardSprite;

    public Transform[] transformJailVisiting;
    public Transform transformInJail;

    private void Awake()
    {
        Instance = this;
    }

}
