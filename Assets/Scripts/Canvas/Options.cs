using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    public Slider sliderMusic;
    public Slider sliderEffects;
    public Slider sliderVoice;
    [Space]
    public TMP_Dropdown dropdownDice;
    public TMP_Dropdown dropdownGameMusic;
    [Space]
    public AudioClip optionsMusicTrack;


    private void Start()
    {
        //sliderMusic.value = AudioManager.Instance.volume[(int)eMixers.music];       //update the value on the slider to reflect the current value in the volume array for that mixer
        //sliderEffects.value = AudioManager.Instance.volume[(int)eMixers.effects];   //is this where the value is changing?
        //sliderVoice.value = AudioManager.Instance.volume[(int)eMixers.voice];
        
        //TODO: update values in dropdowns?
    }

    public void OnBackClicked()
    {
        Debug.Log("<color=yellow>Back Clicked");
        AudioManager.Instance.PlayEffect(eEffect.cancel);

        if(SceneManager.GetActiveScene().buildIndex == (int)eScene.frontEnd || AudioManager.Instance.BGM.clip != AudioManager.Instance.currentTrack)
        {
            AudioManager.Instance.ChangeBGMTrack(AudioManager.Instance.currentTrack);
        }
        Destroy(this.gameObject);
    }

    public void OnMusicVolumeChanged(float _value)
    {
        //Debug.Log("music volume changed");
        AudioManager.Instance.SetMixerLevel(eMixers.music, _value);
    }

    public void OnEffectsVolumeChanged(float _value)
    {
        AudioManager.Instance.SetMixerLevel(eMixers.effects, _value);
    }

    public void OnVoiceVolumeChanged(float _value)
    {
        AudioManager.Instance.SetMixerLevel(eMixers.voice, _value);
    }

    public void OnDropDownDice(int _value)
    {
        //Debug.Log("Value:" + _value);
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        DataManager.Instance.currentDice = _value;
    }

    public void OnDropdownGamemusic(int _value)
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        DataManager.Instance.inGameMusicIndex = _value;
        //Debug.Log("<color=blue>Change Music</color>");
        AudioManager.Instance.ChangeBGMTrack(GameManager.Instance.so_ref.gameMusic[_value].GameMusic);

        
        if(SceneManager.GetActiveScene().buildIndex == (int)eScene.inGame)              //if in game , change current track
        {
            AudioManager.Instance.currentTrack = GameManager.Instance.so_ref.gameMusic[_value].GameMusic;
        }
    }

    public void UpdateFromDataManager()
    {
        dropdownDice.value = DataManager.Instance.currentDice;                  //update current dice
        OnDropDownDice(DataManager.Instance.currentDice);
        dropdownGameMusic.value = DataManager.Instance.inGameMusicIndex;        //update current music
        OnDropdownGamemusic(DataManager.Instance.inGameMusicIndex);

        sliderMusic.value = AudioManager.Instance.volume[(int)eMixers.music];       //update the value on the slider to reflect the current value in the volume array for that mixer
        sliderEffects.value = AudioManager.Instance.volume[(int)eMixers.effects];   //is this where the value is changing?
        sliderVoice.value = AudioManager.Instance.volume[(int)eMixers.voice];
    }
}
