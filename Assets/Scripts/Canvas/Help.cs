using UnityEngine;

public class Help : MonoBehaviour
{
    public void OnAboutClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnUserAgreeClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnPrivacyAndCookie()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnDisableUsageClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnOverviewClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.noGo);
    }

    public void OnBackClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.cancel);
        Destroy(this.gameObject);
    }
}
