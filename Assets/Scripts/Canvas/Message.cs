using UnityEngine;
using TMPro;

[System.Serializable]
public class MessageInfo
{
    public GameObject sender;
    public string action;
    public string title;
    public string message;
    public string confirm;
    public string cancel;

    public MessageInfo(GameObject _sender, string _action,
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
    private MessageInfo messageInfo;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text message;
    [SerializeField] private TMP_Text confirm;
    [SerializeField] private TMP_Text cancel;
    [SerializeField] private GameObject confirmObj;
    [SerializeField] private GameObject cancelObj;

    public void InitCanvas(MessageInfo _Info)
    {
        messageInfo = _Info;
        title.text = messageInfo.title.ToUpper();
        message.text = messageInfo.message;
        confirm.text = messageInfo.confirm;
        cancel.text = messageInfo.cancel;
        confirmObj.SetActive(messageInfo.confirm != "");   //if null on the instantiate, do not show the object
        cancelObj.SetActive(messageInfo.cancel!= "");
    }

    public void onConfirmClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        messageInfo.sender.SendMessage(messageInfo.action);
        Destroy(this.gameObject);
    }

    public void OnCancelClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.cancel);
        Destroy(this.gameObject);
    }
}
