using UnityEngine;
using UnityEngine.Audio;

public enum eGameMusic { nuetral, buggy, shanks, teach, luffy, charlotte, kaido, edward, roger, terminator}
[CreateAssetMenu(fileName = "New GameMusic", menuName = "Create GameMusic")]
public class soGameMusic : ScriptableObject
{
    public AudioClip GameMusic;
    public string GameMusicName;
}
