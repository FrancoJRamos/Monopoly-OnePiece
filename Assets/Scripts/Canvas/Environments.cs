using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Environments : MonoBehaviour
{
    ///<summary>
    /// intialize stage select buttons
    /// update the UI elements on Environment canvas using soEnvironment
    /// 
    /// </summary>

    public static Environments Instance;
    public Image imageEnvironment;
    public TMP_Text textEnvironment;
    public RectTransform grpEnvironmentSelect;
    private wEnvironment[] wEnvironments;

    private void Awake()
    {
        Instance = this;
    }


    private void UpdateScreen()
    {
        DataManager dm = DataManager.Instance;
        imageEnvironment.sprite = GameManager.Instance.so_ref.environments[(int)dm.currentEnvironment].environmentBG;
        textEnvironment.text = GameManager.Instance.so_ref.environments[(int)dm.currentEnvironment].environmentName;
    }

    public void UpdateEnvironment(eEnvironment _Environment)
    {
        DataManager.Instance.currentEnvironment = _Environment;
        UpdateScreen();
    }

    public void InitCanvas()
    {
        wEnvironments = new wEnvironment[8];
        for (int i = 0; i < GameManager.Instance.so_ref.environments.Length; i++)
        {
            wEnvironment widget = Instantiate(Resources.Load("Widgets/" + "wEnvironments") as GameObject, grpEnvironmentSelect).GetComponent<wEnvironment>();
            widget.InitWidget(i);
            wEnvironments[i] = widget;
            if (wEnvironments[i].thisEnvironment == DataManager.Instance.currentEnvironment)
            {
                wEnvironments[i].ToggleSelected(true);
            }
        }
        UpdateEnvironment(DataManager.Instance.currentEnvironment);
    }

    public void HideEnvironmentsSelected()
    {
        for (int i = 0; i < wEnvironments.Length; i++)
        {
            wEnvironments[i].ToggleSelected(false);
        }
    }

    public void OnBackClicked()
    {
        Debug.Log("On Back Clicked(Environments)");

        AudioManager.Instance.PlayEffect(eEffect.cancel);
        Destroy(this.gameObject);
    }
}
