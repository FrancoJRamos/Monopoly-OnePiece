using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Wcenter : MonoBehaviour
{
    public Image messageImage;
    public TMP_Text messageText;
    public Image headerImage;
    public TMP_Text headerText;
    //TODO: add variable to change header color

    
    protected soSpot so_spot;
    protected Player player;
    

    public virtual void InitWidget(soSpot _soSpot)
    {
        PlayerManager pm = PlayerManager.Instance;
        so_spot = _soSpot;
        player = pm.players[pm.curPlayer];

        headerImage.color = FindSoSpotColor.GetHeaderBGColor(_soSpot);
        headerText.color = FindSoSpotColor.GetHeaderTextColor(_soSpot);

        //TODO: handle art cases when comming from chance or community
        if (_soSpot.propertyArtActive)
        {
            messageImage.sprite = _soSpot.propertyArtActive;
        }
        else
        {
            messageImage.sprite = Board.Instance.defaultBoardSprite;
        }
    }

    public virtual void OnManageClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
        //TODO: add manage screen here
    }

    public virtual void OnTradeClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public virtual void DestroySelf()
    {
        EvaluateEndTurn();
        Destroy(this.gameObject);
    }

    public void OnPassClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.cancel);
        DestroySelf();
    }

    public void EvaluateEndTurn()
    {
        CameraManager.Instance.SetCurrentCamera(eCameraPositions.main);
        CanvasManager.Instance.hud.SetRollButton(DiceManager.Instance.isDoubles);
        CanvasManager.Instance.hud.bottomPanel.SetActive(true);
    }

    //public void FindHeaderColor(soSpot  _soSpot)
    //{
    //    //TODO: write switch statment to assign a color to the heder image
    //    //      this lets me remove the color variable from the soSPot

    //    switch (_soSpot.propertyGroup)
    //    {
    //        case ePropertyGroup.none:
    //            headerImage.color = new Color(LerpColor2Float(77), LerpColor2Float(53), LerpColor2Float(32), 1);
    //            headerText.color = Color.white;
    //            break;
    //        case ePropertyGroup.navyBlue:
    //            headerImage.color = new Color(LerpColor2Float(49), LerpColor2Float(33), LerpColor2Float(122), 1);
    //            headerText.color = Color.white;
    //            break;
    //        case ePropertyGroup.babyBlue:
    //            headerImage.color = new Color(LerpColor2Float(199), LerpColor2Float(226), LerpColor2Float(252), 1);
    //            headerText.color = Color.black;
    //            break;
    //        case ePropertyGroup.pink:
    //            headerImage.color = new Color(LerpColor2Float(184), LerpColor2Float(54), LerpColor2Float(128), 1);
    //            headerText.color = Color.white;
    //            break;
    //        case ePropertyGroup.orange:
    //            headerImage.color = new Color(LerpColor2Float(217), LerpColor2Float(99), LerpColor2Float(40), 1);
    //            headerText.color = Color.black;
    //            break;
    //        case ePropertyGroup.red:
    //            headerImage.color = new Color(LerpColor2Float(212), LerpColor2Float(49), LerpColor2Float(31), 1);
    //            headerText.color = Color.white;
    //            break;
    //        case ePropertyGroup.yellow:
    //            headerImage.color = new Color(LerpColor2Float(254), LerpColor2Float(244), LerpColor2Float(81), 1);
    //            headerText.color = Color.black;
    //            break;
    //        case ePropertyGroup.green:
    //            headerImage.color = new Color(LerpColor2Float(62), LerpColor2Float(132), LerpColor2Float(52), 1);
    //            headerText.color = Color.white;
    //            break;
    //        case ePropertyGroup.blue:
    //            headerImage.color = new Color(LerpColor2Float(22), LerpColor2Float(63), LerpColor2Float(158), 1);
    //            headerText.color = Color.white;
    //            break;
    //        case ePropertyGroup.worldGovernment:
    //            headerImage.color = new Color(LerpColor2Float(60), LerpColor2Float(60), LerpColor2Float(60), 1);
    //            headerText.color = Color.white;
    //            break;
    //        case ePropertyGroup.shipDock:
    //            headerImage.color = new Color(LerpColor2Float(115), LerpColor2Float(74), LerpColor2Float(31), 1);
    //            headerText.color = Color.white;
    //            break;
    //        default:
    //            headerImage.color = new Color(LerpColor2Float(212), LerpColor2Float(49), LerpColor2Float(31), 1);
    //            headerText.color = Color.white;
    //            break;
    //    }
    //}

    //private float LerpColor2Float(int n)
    //{
    //    return Mathf.InverseLerp(0, 255, n);
    //}
}
