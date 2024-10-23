using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    public Slider sliderMusic;
    public Slider sliderEffects;
    public Slider sliderVoice;
    [Space]
    public TMP_Dropdown dropdownDice;
    public TMP_Dropdown dropdownGameMusic;

    private void Start()
    {
        sliderMusic.value = AudioManager.Instance.volume[(int)eMixers.music];   //update the value on the slider to reflect the current value in the volume array for that mixer
        sliderEffects.value = AudioManager.Instance.volume[(int)eMixers.effects];
    }

    public void OnBackClicked()
    {
        Debug.Log("<color=yellow>Back Clicked");

        SFXManager.Instance.PlayCancelSound();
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
        Debug.Log("Value:" + _value);
        //imageDice.sprite = GameManager.Instance.so_ref.playerPieces[_value].playerPieceFlag;        //change Image Value to Correspond to Value using so_ref
        SFXManager.Instance.PlayConfirmSound();
        DataManager.Instance.currentDice = _value;
    }

    public void OnDropdownGamemusic(int _value)
    {
        SFXManager.Instance.PlayConfirmSound();
        DataManager.Instance.inGameMusicIndex = _value;
        //if(_value != DataManager.Instance.inGameMusicIndex)
        //{
        //    Debug.Log("<color=blue>Change Music</color>");
        //    AudioManager.Instance.BGM.Stop();
        //    AudioManager.Instance.BGM.clip = GameManager.Instance.so_ref.gameMusic[_value].GameMusic;
        //    AudioManager.Instance.BGM.Play();

        //}
    }

    public void UpdateFromDataManager()
    {
        dropdownDice.value = DataManager.Instance.currentDice;      //update current dice
        OnDropDownDice(DataManager.Instance.currentDice);
        dropdownGameMusic.value = DataManager.Instance.inGameMusicIndex;        //update current music
        OnDropdownGamemusic(DataManager.Instance.inGameMusicIndex);
    }
}
