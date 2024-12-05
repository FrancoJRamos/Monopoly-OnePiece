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
        player = pm.players[pm.curPlayerIndex];

        headerImage.color = FindSoSpotColor.GetHeaderBGColor(_soSpot);
        headerText.color = FindSoSpotColor.GetHeaderTextColor(_soSpot);

        //TODO: handle art cases when comming from chance or community

        if (messageImage != null) 
        {
            if (_soSpot.propertyArtActive)
            {
                messageImage.sprite = _soSpot.propertyArtActive;
            }
            else
            {
                messageImage.sprite = Board.Instance.defaultBoardSprite;
            }
        }
        //if (_soSpot.propertyArtActive)
        //{
        //    messageImage.sprite = _soSpot.propertyArtActive;
        //}
        //else
        //{
        //    messageImage.sprite = Board.Instance.defaultBoardSprite;
        //}
    }

    public virtual void OnManageClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.hud.ChangeCanvasAlpha(0f);
        CanvasManager.Instance.ShowCanvasManage();
    }

    public virtual void OnTradeClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public virtual void DestroySelf()
    {
        Debug.Log("<color=yellow>destroy slef clicked");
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

}
