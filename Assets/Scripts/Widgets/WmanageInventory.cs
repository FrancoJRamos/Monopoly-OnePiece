using UnityEngine;
using UnityEngine.UI;

public class WmanageInventory : MonoBehaviour
{
    public Button buttonObject;

    public virtual void OnPropertyClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        //TODO: load new canvas
    }

    public virtual void OnCardClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
        //TODO: load new canvas
    }
}
