using UnityEngine;
using UnityEngine.Audio;

public enum eMixers { music, effects, voice}
public enum eVoiceType { selected, positive, negative}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [NamedArray(typeof(eMixers))] public AudioMixerGroup[] mixers;
    [NamedArray(typeof(eMixers))] public float[] volume = { 1f, 1f, 1f};  //stores the values that should be on the sliders in options
    [NamedArray(typeof(eMixers))] private string[] strMixers = { "MusicVol", "EffectsVol", "VoiceVol" };    //Has to be the same value as how the mixers are exposed

    public AudioSource BGM;
    public AudioSource Effects;
    public AudioSource Voice;
    [Space]
    public AudioClip currentTrack;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("<color=yellow>Destroy New AudioManager</color>");
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    public void SetMixerLevel(eMixers _mixer, float _soundLevel)
    {
        mixers[(int)_mixer].audioMixer.SetFloat(strMixers[(int)_mixer], Mathf.Log10(_soundLevel)*20f);      //take the incoming mixer store its value as an index, use set float (from audio mixer object[audiomixergroup value] and set the float using a log function. sets its value between -80 and 20
        volume[(int)_mixer] = _soundLevel;                                                                  //updates the appropriate volume element in the array

    }


    public void ChangeBGMTrack(AudioClip _clip)
    {
        BGM.Stop();
        BGM.clip = _clip;
        BGM.Play();
    }

    public void LoadInGameTrack()
    {
        currentTrack = GameManager.Instance.so_ref.gameMusic[DataManager.Instance.inGameMusicIndex].GameMusic;
        //Debug.Log("Play: " + GameManager.Instance.so_ref.gameMusic[DataManager.Instance.inGameMusicIndex].GameMusicName);
        ChangeBGMTrack(currentTrack);
    }

    public void LoadFrontEndTrack()
    {
        currentTrack = GameManager.Instance.so_ref.gameMusic[(int)eGameMusic.title].GameMusic;
        ChangeBGMTrack(currentTrack);
    }

    public void PlayEffect(eEffect _effect)
    {
        Effects.PlayOneShot(GameManager.Instance.so_ref.gameEffects[(int)_effect]);

        //Debug.Log("mixer [" + eMixers.effects + "] volume set as [" + volume[(int)eMixers.effects] +"]");
    }

    public void PlayVoice(ePlayerPiece _piece, eVoiceType _voiceType)
    {
        switch (_voiceType)
        {
            case eVoiceType.selected:
                Voice.PlayOneShot(GameManager.Instance.so_ref.playerPieces[(int)_piece].playerPieceVoiceSelected);
                break;
            case eVoiceType.positive:
                //play clip here
                break;
            case eVoiceType.negative:
                //play clip here
                break;
            default:
                break;
        }
    }
}
