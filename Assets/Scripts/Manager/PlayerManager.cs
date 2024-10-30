using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;
    public Player[] players;
    
    public const int maxPlayers = 4;

    public bool arePlayersCreated = false;

    public int curPlayer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("<color=yellow>Destroy New DataManager</color>");
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            curPlayer++;
            if(curPlayer > 2)   // for each, if not none, step into that player
            {
                curPlayer = 0;
            }

            ChangePlayer();
        }
    }

    public void ChangePlayer()
    {
        for (int i = 0; i < maxPlayers; i++)
        {
            players[i].ChangeCurrent(false);
        }
        players[curPlayer].ChangeCurrent(true);
    }

    public void CreatePlayers()
    {
        GameManager gm = GameManager.Instance;
        players = new Player[maxPlayers];

        for (int i = 0; i < maxPlayers; i++)
        {
            players[i] = new GameObject().AddComponent<Player>();
            players[i].transform.SetParent(this.transform);
            players[i].name = "Player " + (i + 1).ToString();   //change the object name
            players[i].playerIndex = i;
            players[i].playerName = players[i].name;            //change the variable in player script
            players[i].so_PlayerPiece = gm.so_ref.playerPieces[i];//initialize so_playerpiece in player script with the so object found in ref using the index of i
            players[i].playerColor = gm.so_ref.playerColors[i];
            players[i].so_PlayerType = gm.so_ref.playerTypes[(int)ePlayerType.none];
        }

        players[0].so_PlayerType = gm.so_ref.playerTypes[(int)ePlayerType.human];
        players[1].so_PlayerType = gm.so_ref.playerTypes[(int)ePlayerType.ai];

        arePlayersCreated = true;
    }

    public void UpdatePlayersForGame()
    {
        GameManager gm = GameManager.Instance;
        DataManager dm = DataManager.Instance;

        for (int i = 0; i < maxPlayers; i++)
        {
            players[i].playerMoney = dm.startingMoney;
            players[i].playerMaxHP = gm.so_ref.playerPieces[(int)players[i].so_PlayerPiece.playerPiece].playerPieceHP;
            players[i].playerCurrentHP = players[i].playerMaxHP;
            players[i].playerATK = gm.so_ref.playerPieces[(int)players[i].so_PlayerPiece.playerPiece].playerPieceATK;
            players[i].playerDEF = gm.so_ref.playerPieces[(int)players[i].so_PlayerPiece.playerPiece].playerPieceDEF;
            players[i].playerEvade = gm.so_ref.playerPieces[(int)players[i].so_PlayerPiece.playerPiece].playerPieceEvade;
        }

    }

    public bool CheckForDupePieces(int _playerIndex)
    {
        for (int i = 0; i < players.Length; i++)    //step through all players
        {
            if (i != _playerIndex && players[i].so_PlayerType.playerType != ePlayerType.none)  //not looking at self, and current type is selected by a human or ai
            {
                if (players[_playerIndex].so_PlayerPiece.playerPiece == players[i].so_PlayerPiece.playerPiece)  //return true if current player index is the same as a player index assigned to an active player
                {
                    return true;
                }
            }
        }
        return false;
    }

    public PlayerManager WritePlayerManager()
    {
        return this;
    }

    public void LookForNextPlayer()     //Look for next player by referencing the player as a variable instead of the index? 10/29/24, could be useful in managing turns by knowing who current player is
    {

        //start for loop at current player's index - instead of starting a for loop @ 0
        //increment from there, look for next available player
        //once found play animation & set to current player
        int index = 0;

        Debug.Log("looking for next player");
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].isPlayerCurrent)      //look for the current that is active
            {
                Debug.Log("set current player to inactive");
                players[i].ChangeCurrent(false);
                index = i;
            }

            bool nextPlayerFound = false;
            do
            {
                index++;

                if (index >= maxPlayers) index = 0;
                Debug.Log("loop search entered with index: " + index);

                if (players[index].so_PlayerType.playerType != ePlayerType.none)        //if next player is not none type, set the next player as active
                {
                    nextPlayerFound = true;
                    players[index].ChangeCurrent(true);
                }
            }
            while (!nextPlayerFound);
        }
    }

    public void LookForFirstPlayer()
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].so_PlayerType.playerType != ePlayerType.none)
            {
                players[i].ChangeCurrent(true);
                return;
            }
        }
    }
}
