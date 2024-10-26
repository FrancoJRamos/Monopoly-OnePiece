using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class wMessage : MonoBehaviour
{
    public TMP_Text header;
    public TMP_Text message;

    public void InitWidget(string _header, string _message)
    {
        header.text = _header;

        message.text = _message;
    }

    public void OnCancelClicked()
    {
        Destroy(this.gameObject);
    }

    public void OnConfirmClicked()
    {
        SceneLoader.Instance.LoadScene(eScene.frontEnd);
    }
}
