using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public static CanvasManager instance;

    private void Awake()
    {
        instance = this;
    }

    public void ShowCanvasFrontEnd()
    {
        Instantiate(Resources.Load("Canvas/" + "Canvas_FrontEnd") as GameObject);
    }

    public void ShowCanvasSetup()
    {
        Setup _setup = Instantiate(Resources.Load("Canvas/" + "Canvas_Setup") as GameObject).GetComponent<Setup>();
        _setup.InitCanvas();
    }

    public void ShowCanvasCharacterSelect()
    {
        Instantiate(Resources.Load("Canvas/" + "Canvas_CharacterSelect") as GameObject);
    }
}
