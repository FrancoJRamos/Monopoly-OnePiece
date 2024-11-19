using System;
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

    public void CreatePropertyManager()
    {
        Debug.Log("<color=orange>create Property Manager</color>");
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
        Debug.Log("<color=yellow>Player Info Widget Stored");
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
            Debug.Log("player info not initialized for "+ GameManager.Instance.so_ref.playerPieces[PlayerManager.Instance.curPlayer].playerPiece);
        }
    }

    
    public void MovePlayer(int _diceRoll)      //call after a die value has been found
    {
        if (_diceRoll != 0) //0 defined as the value that sends to jail inside DiceManager
        {

            pos += _diceRoll;

            //TODO: pass go            
        }
        else
        {
            //TODO: go to jail
            Debug.Log("<color=orange>too many doubles</color>");
            Debug.Log("<color=orange>GO TO JAIL >:(</color>");
            
            

        }

        MovePieceToSpot((int)pos);
    }

    public void MovePieceToSpot (int _pos)
    {
        GameManager gm = GameManager.Instance;
        PlayerManager pm = PlayerManager.Instance;
        Transform transform = Board.Instance.spots[_pos].gameObject.transform;

        Vector3 newPos = new Vector3(
            transform.position.x + pm.offsets[playerIndex].x,
            transform.position.y,
            transform.position.z + pm.offsets[playerIndex].y);
        playerPiece.transform.SetPositionAndRotation(newPos, transform.rotation);

        //TODO: handle event based on what spot is passed in
        //TODO: call message prompt for the spot you are on.
        Board b = Board.Instance;

        CanvasManager.Instance.ShowWidgetPurchase(b.spots[_pos].so_Spot);
        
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
}
