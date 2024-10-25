using UnityEngine;
using UnityEngine.UI;

public class wEnvironment : MonoBehaviour
{
    //initiallize your ui elements taking in an index value and referencing so_ref
    //start a call in Environments.cs to update the screen using the type of button clicked sending an enum for environment
    //toggle your imageSelected on or off based on an input bool
    //on click start the call to environment.cs and turn toggle your imageSelected to on

    public Image imageEnvironment;
    public Image imageSelected;
    public eEnvironment thisEnvironment;

    public void ToggleSelected(bool _state)
    {
        imageSelected.gameObject.SetActive(_state);
    }

    public void OnButtonClicked()
    {
        Environments.Instance.UpdateEnvironment(thisEnvironment);
        Environments.Instance.HideEnvironmentsSelected();
        ToggleSelected(true);
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        DataManager.Instance.currentEnvironment = thisEnvironment;
    }

    public void InitWidget(int _index)
    {
        imageEnvironment.sprite = GameManager.Instance.so_ref.environments[_index].environmentPreview;
        thisEnvironment = GameManager.Instance.so_ref.environments[_index].environment;
    }
}
