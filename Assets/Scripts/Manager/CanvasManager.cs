using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public static CanvasManager Instance;
    public HUD hud;
    public Manage manage;
    public RectTransform blankTransform;

    private void Awake()
    {
        Instance = this;
    }

    public void ShowCanvasFrontEnd()
    {
        Instantiate(Resources.Load("Canvas/" + "Canvas_FrontEnd") as GameObject);
    }
    public void ShowCanvasTitleScreen()
    {
        Instantiate(Resources.Load("Canvas/" + "Canvas_TitleScreen") as GameObject);
    }

    public void ShowCanvasSetup()
    {
        Setup _setup = Instantiate(Resources.Load("Canvas/" + "Canvas_Setup") as GameObject).GetComponent<Setup>();
        _setup.InitCanvas();
    }

    public void ShowCanvasCharacterSelect(int incomingPieceIndex)
    {
        CharacterSelect _characterSelect = Instantiate(Resources.Load("Canvas/" + "Canvas_CharacterSelect") as GameObject).GetComponent<CharacterSelect>();
        _characterSelect.InitCanvas(incomingPieceIndex);
    }

    public void ShowCanvasOptions()
    {
        Options _options =  Instantiate(Resources.Load("Canvas/" + "Canvas_Options") as GameObject).GetComponent<Options>();
        AudioManager.Instance.ChangeBGMTrack(_options.optionsMusicTrack);
        _options.UpdateFromDataManager();
    }

    public void ShowCanvasEnvironments()
    {
        Environments _environments = Instantiate(Resources.Load("Canvas/" + "Canvas_Environments") as GameObject).GetComponent<Environments>();
        _environments.InitCanvas();
    }

    public void ShowCanvasOpeningMovie()
    {
        Instantiate(Resources.Load("Canvas/" + "Canvas_OpeningVideo") as GameObject);
    }

    public void ShowCanvasHelpAndAbout()
    {
        Instantiate(Resources.Load("Canvas/" + "Canvas_Help") as GameObject);
    }

    public void ShowCanvasHUD()
    {
        hud = Instantiate(Resources.Load("Canvas/"+"Canvas_HUD") as GameObject).GetComponent<HUD>();
        hud.InitCanvas();
    }

    public void ShowCanvasPause(HUD _hud)
    {
        Pause _pause=Instantiate(Resources.Load("Canvas/" + "Canvas_Pause") as GameObject).GetComponent<Pause>();
        _pause.hud = _hud;
    }

    public void ShowWidgetPurchase(soSpot _soSpot)
    {
        WcenterPurchase scr =  Instantiate(Resources.Load("Widgets/" + "wPurchase") as GameObject, hud.panelCenter).GetComponent<WcenterPurchase>();
        scr.InitWidget(_soSpot);
    }

    public static void ShowCanvasMessage(Popup _info)
    {
        Message _message = Instantiate(Resources.Load("Canvas/" + "Canvas_Message") as GameObject).GetComponent<Message>();
        _message.InitCanvas(_info);
    }

    public void ShowWidgetRent(soSpot _soSpot)
    {
        WcenterRent scr = Instantiate(Resources.Load("Widgets/" + "wRent") as GameObject, hud.panelCenter).GetComponent<WcenterRent>();
        scr.InitWidget(_soSpot);
    }

    public void ShowWidgetGetCard(soSpot _soSpot)
    {
        WcenterGetCard scr = Instantiate(Resources.Load("Widgets/" + "wGetCard") as GameObject, hud.panelCenter).GetComponent<WcenterGetCard>();
        scr.InitWidget(_soSpot);
    }

    public void ShowWidgetSpotEvent(soSpot _soSpot)
    {
        WcenterEvent scr = Instantiate(Resources.Load("Widgets/" + "wSpotEvent") as GameObject, hud.panelCenter).GetComponent<WcenterEvent>();
        scr.InitWidget(_soSpot);
    }

    public void ShowCanvasManage()
    {
        manage = Instantiate(Resources.Load("Canvas/" + "Canvas_Manage") as GameObject).GetComponent<Manage>();
        manage.InitCanvas();
    }

    public void ShowCanvasMoreInfo(PropertyOwnership _ownership=null)
    {
        MoreInfo scr = Instantiate(Resources.Load("Canvas/" + "Canvas_MoreInfo") as GameObject).GetComponent<MoreInfo>();
        scr.InitCanvas(_ownership);
    }
    public void ShowWidgetBribe(soSpot _soSpot)
    {
        WcenterBribe scr = Instantiate(Resources.Load("Widgets/" + "wBribe") as GameObject, hud.panelCenter).GetComponent<WcenterBribe>();
        scr.InitWidget(_soSpot);
    }

    public void ShowWidgetDice(int _result1,  int _result2)
    {
        Wdice scr = Instantiate(Resources.Load("Widgets/"+"wDice") as GameObject, hud.panelCenter).GetComponent<Wdice>();
        scr.InitWidget(_result1, _result2);
    }
    public void ShowWidgetDice(int _result1)
    {
        Wdice scr = Instantiate(Resources.Load("Widgets/" + "wDice") as GameObject, blankTransform).GetComponent<Wdice>();
        scr.InitWidget(_result1);
    }

    public void ShowJailWidget(Player _curPlayer)
    {
        Wjail scr =  Instantiate(Resources.Load("Widgets/" + "wJail") as GameObject, hud.panelCenter).GetComponent<Wjail>();
        scr.InitWidget(Board.Instance.spots[(int)ePos.ImpelDown_Visiting].so_Spot);
    }

    public void ShowHouseRulesCanvas()
    {
        Instantiate(Resources.Load("Canvas/" + "canvas_HouseRules") as GameObject);
    }

    public void ShowCombatCanvas(Player agressor, Player defender)
    {
        Debug.Log("ShowCombatCanvas Called>:(");
        Combat scr = Instantiate(Resources.Load("Canvas/"+ "Canvas_Combat") as GameObject).GetComponent<Combat>();
        scr.InitiallizeCanvas(agressor, defender);
    }
}
