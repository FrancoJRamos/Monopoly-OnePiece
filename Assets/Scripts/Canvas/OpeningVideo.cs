using UnityEngine;

public class OpeningVideo : MonoBehaviour
{
    //When button is clicked, transition into Front End 

    public void OnSkipClicked()
    {
        Debug.Log("<color=yellow>Skip button clicked");
        SceneLoader.Instance.LoadFrontEnd();
    }
}
