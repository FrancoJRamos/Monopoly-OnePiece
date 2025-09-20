using UnityEngine;

[CreateAssetMenu(fileName = "ReadMe", menuName = "Create ReadMe")]
public class soReadMe : ScriptableObject
{
    [TextArea(30, 20)]
    public string readmeText = "This is your README. Add project notes here";
}
