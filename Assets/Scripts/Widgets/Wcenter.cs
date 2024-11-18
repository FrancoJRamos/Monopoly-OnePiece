using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Wcenter : MonoBehaviour
{
    public Image messageImage;
    public TMP_Text messageText;
    public Image headerImage;
    //TODO: add variable to change header color

    protected soSpot so_spot;
    protected Player player;
    

    public virtual void InitWidget(soSpot _soSpot)
    {
        PlayerManager pm = PlayerManager.Instance;
        so_spot = _soSpot;
        player = pm.players[pm.curPlayer];
        
        CanvasManager.Instance.hud.bottomPanel.SetActive(false);
        //TODO: handle cases when comming from chance or community
        if(_soSpot.propertyArtActive)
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
        DestroySelf();
    }

    public void EvaluateEndTurn()
    {
        //TODO: from CanvasMgr, set roll dice active based on bool tracking if a double is rolled
        

        CanvasManager.Instance.hud.bottomPanel.SetActive(true);
    }

    public void FindHeaderColor(soSpot  _soSpot)
    {
        //TODO: write switch statment to assign a color to the heder image
        //      this lets me remove the color variable from the soSPot

        switch (_soSpot.propertyGroup)
        {
            case ePropertyGroup.none:
                headerImage.color = new Color(lerpColor2Float(185), lerpColor2Float(114), lerpColor2Float(25), 1);
                break;
            case ePropertyGroup.navy:
                break;
            case ePropertyGroup.babyBlue:
                break;
            case ePropertyGroup.pink:
                break;
            case ePropertyGroup.orange:
                break;
            case ePropertyGroup.red:
                break;
            case ePropertyGroup.yellow:
                break;
            case ePropertyGroup.green:
                break;
            case ePropertyGroup.blue:
                break;
            case ePropertyGroup.worldGovernment:
                break;
            case ePropertyGroup.shipDock:
                break;
            default:
                break;
        }
    }

    private float lerpColor2Float(int n)
    {
        return Mathf.InverseLerp(0, 255, n);
    }
}
