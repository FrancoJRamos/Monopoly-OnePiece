using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    ///<summary>
    /// hold information needed for a player
    ///     for Front End:
    ///         index value
    ///         name
    ///         player type
    ///         player piece
    ///         color
    ///</summary>

    [Header("Front End")]
    public int playerIndex;
    public string playerName;
    public soPlayerType so_PlayerType; //set none as default value
    public soPlayerPiece so_PlayerPiece;
    public Color playerColor;
    
    private wPlayerInfo thisPlayerInfo; // use as shortcut to update HUD from Player script when in InGame Scene?
    [HideInInspector] public bool isPlayerBountyActive = false;

     public int playerMoney;
    [HideInInspector] public int playerBounty;

    [HideInInspector] public int playerCurrentHP;
    [HideInInspector] public int playerMaxHP;
    [HideInInspector] public int playerATK;
    [HideInInspector] public int playerDEF;
    [HideInInspector] public int playerEvade;

    [Header("InGame")]
    public ePos pos;
    public GameObject playerPiece;
    public PropertyManager propertyManager;
    //[SerializeField] private float moveSpeed = .5f;
    //[SerializeField] private float moveDelay = 1.5f;
    //[SerializeField] private float cameraDelay = 1.5f;
    private ePos startPos;
    public bool isInJail;
    public int turnsInJail;


    public void CreatePropertyManager()
    {
        if (!propertyManager) propertyManager = gameObject.AddComponent<PropertyManager>();   //property manager resets itself when its loaded
        //this could also have been done through the inspector, but is an example of how to do it programmatically
    }

    public void IncrementPlayerType()
    {
        ePlayerType type = so_PlayerType.playerType;
        type++;
        if(type == ePlayerType.terminator)
        {
            type = 0;
        }
        so_PlayerType = GameManager.Instance.so_ref.playerTypes[(int)type];
    }

    public void SetPlayerPiece(int _index)
    {
        so_PlayerPiece = GameManager.Instance.so_ref.playerPieces[_index];
    }

    public void SetPlayerInfo(wPlayerInfo _Info)
    {
        thisPlayerInfo = _Info;
    }

    public void ChangeCurrent(bool _state)
    {
        if(thisPlayerInfo != null)
        {
            thisPlayerInfo.UIUpdateCurrentPlayer(_state);
        }
        else
        {
            Debug.Log("player info not initialized for "+ GameManager.Instance.so_ref.playerPieces[PlayerManager.Instance.curPlayerIndex].playerPiece);
        }
    }

    
    public void MovePlayer(int _diceRoll)      //call after a die value has been found
    {
        bool isPassGo = false;
        startPos = pos;

        CameraManager.Instance.SetCurrentCamera(eCameraPositions.center, playerPiece.transform);

        if (_diceRoll != 0) pos += _diceRoll;
        //0 defined as the value that sends to jail inside DiceManager
        else
        {
            //TODO: go to jail
            Debug.Log("<color=orange>too many doubles</color>");
            Debug.Log("<color=orange>GO TO JAIL >:(</color>");
        }

        if (pos >= ePos.terminator)
        {
            isPassGo = true;
            pos -= ePos.terminator;
            //change money inside of coroutine
        }

        StartCoroutine(MoveToSpot(isPassGo, _diceRoll));

    }

    IEnumerator MoveToSpot (bool _isPassGo, int _dieRoll)
    {
        int totalSteps = pos - startPos;
        int curStep = 0;
        int newPos = 0; //the actual spot we need to go to next

        if (_isPassGo) totalSteps = _dieRoll;


        yield return new WaitForSeconds(CameraManager.Instance.moveDelay);    //transition time for character movement & dice
        while(curStep < totalSteps)
        {
            yield return new WaitForSeconds(CameraManager.Instance.moveSpeed); //transition time for each space movement
            curStep++;
            newPos = ((int)startPos + curStep) % (int)ePos.terminator;  //gets remainder
            if (newPos == (int)ePos.ReverseMountain)
            {
                ChangeMoneyOnHand(DataManager.Instance.moneyOnGo);
                AudioManager.Instance.PlayEffect(eEffect.reverseMountain);
                
            }
            MovePieceToSpot(newPos);
        }
        yield return new WaitForSeconds(CameraManager.Instance.camDelay);    //transition time to next camera
        SetLandingSpot();
    }


    public void MovePieceToSpot (int _pos)
    {
        GameManager gm = GameManager.Instance;
        PlayerManager pm = PlayerManager.Instance;
        Transform transform = Board.Instance.spots[_pos].gameObject.transform;
        Vector3 newPos;
        if (_pos != (int)ePos.ImpelDown_Visiting)
        {
            newPos = new Vector3(
            transform.position.x + pm.offsets[playerIndex].x,
            transform.position.y,
            transform.position.z + pm.offsets[playerIndex].y);
        }
        else
        {
            newPos = Board.Instance.transformJailVisiting[playerIndex].position;
        }
        playerPiece.transform.SetPositionAndRotation(newPos, transform.rotation);   //blank into the next spot
        
    }

    public void SetLandingSpot()
    {
        CameraManager.Instance.SetCurrentCamera(eCameraPositions.overhead, this.playerPiece.transform);

        soSpot so_Spot = Board.Instance.spots[(int)pos].so_Spot;
        Player owner = PlayerManager.Instance.WhoOwnsSpot(so_Spot);
        if (owner == null)  //not owned by player, show purchase
        {
            //TODO: handle event based on what spot is passed in
            //TODO: call message prompt for the spot you are on.
            switch (so_Spot.posType)
            {
                case ePosType.property:
                    CanvasManager.Instance.ShowWidgetPurchase(so_Spot);
                    break;
                case ePosType.bribe:
                    CanvasManager.Instance.ShowWidgetBribe(so_Spot);
                    break;
                case ePosType.chest:
                case ePosType.chance:
                    CanvasManager.Instance.ShowWidgetGetCard(so_Spot);
                    break;
                case ePosType.free:
                case ePosType.toJail:
                    CanvasManager.Instance.ShowWidgetSpotEvent(so_Spot);
                    //TODO: go to jail from the widget
                    break;
                default:
                    Debug.Log("case not handled for: " + so_Spot.posType);
                    CanvasManager.Instance.ShowWidgetSpotEvent(so_Spot);
                    break;
            }
        }
        else if (owner == this) //owned by player
        {
            Debug.Log("Owned by current player");
            CanvasManager.Instance.hud.bottomPanel.SetActive(true);
        }
        else    //owned by another player, pay rent
        {
            CanvasManager.Instance.ShowWidgetRent(so_Spot);
        }
    }

    public void ChangeMoneyOnHand(int _amount)
    {
        playerMoney += _amount;
        thisPlayerInfo.UpdateMoneyOnHand(playerMoney);
        
    }

    public bool CanPlayerAfford(int _amount)
    {
        if (playerMoney < Mathf.Abs(_amount))
        {
            return false;
        }

        return true;
    }

    public void SetJailInfo()
    {

        pos = ePos.ImpelDown_Visiting;
        //Transform newTransform = Board.Instance.transformInJail;
        //PlayerManager pm = PlayerManager.Instance;

        //TODO: go to camera for jail
        //CameraManager.Instance.SetCurrentCamera(eCameraPositions.jail);

        //Vector3 newPos = new Vector3(
        //    newTransform.position.x + pm.offsets[playerIndex].x,
        //    newTransform.position.y,
        //    newTransform.position.z + pm.offsets[playerIndex].y);

        //playerPiece.transform.SetPositionAndRotation(newPos, transform.rotation);   //blank into the next spot

        isInJail = true;    //When a player in jail's turn starts, turn on the jail menu
        StartCoroutine(MoveToJail());
    }

    IEnumerator MoveToJail()
    {
        Debug.Log("coroutine called");
        Transform newTransform = Board.Instance.transformInJail;
        PlayerManager pm = PlayerManager.Instance;

        CameraManager.Instance.SetCurrentCamera(eCameraPositions.jail);
        yield return new WaitForSeconds(CameraManager.Instance.moveDelay);
        Vector3 newPos = new Vector3(
            newTransform.position.x + pm.offsets[playerIndex].x,
            newTransform.position.y,
            newTransform.position.z + pm.offsets[playerIndex].y);

        //TODO: animation call here
        playerPiece.transform.SetPositionAndRotation(newPos, transform.rotation);   //blank into the next spot
        
        yield return new WaitForSeconds(CameraManager.Instance.camDelay);
        PlayerManager.Instance.AdvanceCurPlayer();

        //switch camera to jail view
        //wait for buildup
        //play character animation
        //wait for release
    }
}
