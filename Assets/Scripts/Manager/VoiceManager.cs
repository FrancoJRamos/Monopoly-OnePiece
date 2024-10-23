using UnityEngine;
using UnityEngine.UI;   

public class VoiceManager : MonoBehaviour
{
    public VoiceManager Instance;
    private AudioSource voiceSource;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayVoiceLine (AudioClip _clip)
    {
        if (voiceSource)
        {
            voiceSource.PlayOneShot(_clip);
        }
        else
        {
            Debug.Log("<color=orange>Voice Audio Source not Initialized");
        }
    }
}
