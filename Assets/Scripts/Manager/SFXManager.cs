using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;


public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;
    private AudioSource thisAudioSource;
    public AudioClip confirm, cancel;

    private void Awake()
    {
        Instance = this;
        if (GetComponent<AudioSource>())
        {
            thisAudioSource = GetComponent<AudioSource>();
        }
        else 
        {
            Debug.Log("<color=orange>audio source not found</color>");
        }
    }

    public void PlayConfirmSound()
    {
        if (confirm !=null)
        {
            thisAudioSource.PlayOneShot(confirm);
        }
        else
        {
            Debug.Log("<color=orange>confirm sound not initialized</color>");
        }
        
    }

    public void PlayCancelSound()
    {
        if (cancel != null) 
        {
            thisAudioSource.PlayOneShot(cancel);
        }
        else
        {
            Debug.Log("<color=orange>cancel sound not initialized</color>");
        }
    }
}
