using UnityEngine;
using TMPro;

[System.Serializable]
public class Popup
{
    public GameObject sender;
    public string action;
    public string title;
    public string message;
    public string confirm;
    public string cancel;

    public Popup(GameObject _sender, string _action,
        string _title, string _message, string _confirm, string _cancel)
    {
        sender = _sender;
        action = _action;
        title = _title;
        message = _message;
        confirm = _confirm;
        cancel = _cancel;
    }
}

public class Message : MonoBehaviour
{
    private Popup popup;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text message;
    [SerializeField] private TMP_Text confirm;
    [SerializeField] private TMP_Text cancel;
    [SerializeField] private GameObject confirmObj;
    [SerializeField] private GameObject cancelObj;

    public void InitCanvas(Popup _Info)
    {
        popup = _Info;
        title.text = popup.title.ToUpper();
        message.text = popup.message;
        confirm.text = popup.confirm;
        cancel.text = popup.cancel;
        confirmObj.SetActive(popup.confirm != "");   //if null on the instantiate, do not show the object
        cancelObj.SetActive(popup.cancel!= "");
    }

    public void OnConfirmClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        popup.sender.SendMessage(popup.action);
        Destroy(this.gameObject);
    }

    public void OnCancelClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.cancel);
        Destroy(this.gameObject);
    }
}
