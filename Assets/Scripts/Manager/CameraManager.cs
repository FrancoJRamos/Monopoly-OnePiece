using UnityEngine;

public enum eCameraPositions { main, center, overhead, jail}

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;

    [NamedArray(typeof(eCameraPositions))] public Transform[] camPositions;
    [SerializeField] eCameraPositions curPosition;
    [SerializeField] Transform target;   //Piece that is moving
    [SerializeField] Transform cameraTransform;  //The camera in the scene
    public float moveSpeed, camDelay, moveDelay;

    private void Awake()
    {
        Instance = this;
        cameraTransform = Camera.main.transform;
    }

    public void SetCurrentCamera(eCameraPositions _cameraPosition, Transform _target = null)
    {
        curPosition = _cameraPosition;
        target = _target;
        cameraTransform.SetParent(camPositions[(int)curPosition]);
        cameraTransform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        Debug.Log("<color=orange>Set Camera Called</color>");
        if(curPosition == eCameraPositions.overhead)
        {
            //exceptions for overhead, attach to player
            Player player = PlayerManager.Instance.players[PlayerManager.Instance.curPlayerIndex];
            Transform spot = Board.Instance.spots[(int)player.pos].transform;

            Transform newCamTransform = camPositions[(int)eCameraPositions.overhead];
            newCamTransform.SetParent(spot);
            Vector3 pos = new Vector3(0f, newCamTransform.position.y,0f);
            newCamTransform.localPosition = pos;
            Quaternion rot = Quaternion.Euler(newCamTransform.eulerAngles.x, 90f, 0f);
            newCamTransform.localRotation = rot;

        }
    }

    private void LateUpdate()
    {
        if(curPosition == eCameraPositions.center && target)
        {
            cameraTransform.LookAt(target);
        }
    }
}
