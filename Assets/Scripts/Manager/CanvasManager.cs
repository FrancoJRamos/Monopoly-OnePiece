using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public static CanvasManager Instance;
    public HUD hud;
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
        _setup.LoadFromDataManager();
    }

    public void ShowCanvasCharacterSelect(int incomingPieceIndex)
    {
        CharacterSelect _characterSelect = Instantiate(Resources.Load("Canvas/" + "Canvas_CharacterSelect") as GameObject).GetComponent<CharacterSelect>();
        _characterSelect.InitCanvas(incomingPieceIndex);
    }

    public void ShowCanvasOptions()
    {
        Options _options =  Instantiate(Resources.Load("Canvas/" + "Canvas_Options") as GameObject).GetComponent<Options>();
        _options.UpdateFromDataManager();
        AudioManager.Instance.ChangeBGMTrack(_options.optionsMusicTrack);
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

    //public void ShowWidgetMessage(string _header,  string _message, RectTransform _parent)
    //{
    //    wMessage _wMessage = Instantiate(Resources.Load("Widgets/" + "wMessage") as GameObject, _parent).GetComponent<wMessage>();
    //    _wMessage.InitWidget(_header, _message);
    //}

    public static void ShowCanvasMessage(MessageInfo _info)
    {
        Message _message = Instantiate(Resources.Load("Canvas/" + "Canvas_Message") as GameObject).GetComponent<Message>();
        _message.InitCanvas(_info);
    }
}
