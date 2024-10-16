using UnityEngine;

public enum eEnvironment { Buggy, Shanks, Teach, Luffy, Charlotte, Kaido, Edward, Roger, terminator }
[CreateAssetMenu(fileName = "New Environment", menuName = "Create Environment")]
public class soEnvironment : ScriptableObject
{
    public eEnvironment environment;
    public string environmentName;
    public Sprite environmentBG;
    public Sprite environmentPreview;

}
