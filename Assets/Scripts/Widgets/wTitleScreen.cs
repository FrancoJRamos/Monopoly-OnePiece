using UnityEngine;


public class wTitleScreen : MonoBehaviour
{
    private RectTransform thisTransform;
    public float speed;
    private RectTransform parentTransform;


    private void Start()
    {
        thisTransform = GetComponent<RectTransform>();
    }
    private void Update()
    {
        //move transform to the right of the screen, once beyond the bounds of the screen, instantiate new widget at starting point and delete self

     
        thisTransform.localPosition = new Vector2(thisTransform.localPosition.x + speed *Time.deltaTime, thisTransform.localPosition.y);
    }
}
