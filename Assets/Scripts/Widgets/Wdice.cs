using UnityEngine;
using UnityEngine.UI;
public class Wdice : MonoBehaviour
{
    [SerializeField]private Image imageDie1, imageDie2;
    [SerializeField] Sprite[] dieSprites;

    public void InitWidget(int _die1, int _die2)
    {
        GetImage(_die1, imageDie1);
        GetImage(_die2, imageDie2);

        Invoke(nameof(DestroySelf),1f);
    }

    public void InitWidget(int _die1)
    {
        GetImage(_die1 , imageDie1);
        imageDie2.gameObject.SetActive(false);

        Invoke (nameof(DestroySelf),1f);
    }

    private void GetImage(int _value, Image _die)
    {
        Sprite spriteResult= Board.Instance.defaultBoardSprite;

        if (_value > 0 && _value <= dieSprites.Length) 
        {
            spriteResult = dieSprites[_value-1];
        }
        _die.sprite = spriteResult;

    }

    private void DestroySelf()
    {
        Destroy(this.gameObject);
    }
}
