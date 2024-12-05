using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;
    public Player[] players;
    
    public const int maxPlayers = 4;

    public bool arePlayersCreated = false;

    public int curPlayer;

    public Vector2[] offsets = new Vector2[] { new Vector2 (-0.013f, 0.013f), new Vector2 (-0.013f, -0.013f),
                                                new Vector2 (0.013f, 0.013f), new Vector2 (0.013f, -0.013f)};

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
            AdvanceCurPlayer();

        }
    }

    public void AdvanceCurPlayer()
    {
        curPlayer++;

        if (curPlayer >= maxPlayers)   // for each, if not none, step into that player
        {
            curPlayer = 0;
        }
        if (players[curPlayer].so_PlayerType.playerType == ePlayerType.none)
        {
            AdvanceCurPlayer();
        }
        ChangeCurPlayerUI();
        DiceManager.Instance.ResetDice();
        //CameraManager.Instance.SetCurrentCamera(eCameraPositions.main);
    }

    public void ChangeCurPlayerUI()
    {
        for (int i = 0; i < maxPlayers; i++)
        {
            if (players[i].so_PlayerType.playerType != ePlayerType.none) players[i].ChangeCurrent(false);
        }
        players[curPlayer].ChangeCurrent(true);

        if (players[curPlayer].isInJail)
        {
            //hide bottom bar
            //bring up jail widget

            Debug.Log("<color=orange> Player in Jail</color>");
        }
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

        //for (int i = 0; i < maxPlayers; i++)
        //{
        //    players[i].playerMoney = dm.startingMoney;
        //    players[i].playerMaxHP = gm.so_ref.playerPieces[(int)players[i].so_PlayerPiece.playerPiece].playerPieceHP;
        //    players[i].playerCurrentHP = players[i].playerMaxHP;
        //    players[i].playerATK = gm.so_ref.playerPieces[(int)players[i].so_PlayerPiece.playerPiece].playerPieceATK;
        //    players[i].playerDEF = gm.so_ref.playerPieces[(int)players[i].so_PlayerPiece.playerPiece].playerPieceDEF;
        //    players[i].playerEvade = gm.so_ref.playerPieces[(int)players[i].so_PlayerPiece.playerPiece].playerPieceEvade;
        //}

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

    public void LookForFirstPlayer()
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].so_PlayerType.playerType != ePlayerType.none)
            {
                curPlayer = players[i].playerIndex;

                Debug.Log("Player index starting @ "+curPlayer);

                ChangeCurPlayerUI();
                return;
            }
        }
    }

    public void CreatePieces()
    {
        GameManager gm = GameManager.Instance;
        Transform transform = Board.Instance.spots[0].gameObject.transform;

        for (int i = 0; i < maxPlayers; i++)
        {
            if (players[i].so_PlayerType.playerType != ePlayerType.none)
            {
                Vector3 newPos = new Vector3(   transform.position.x + offsets[i].x,
                                                transform.position.y,
                                                transform.position.z + offsets[i].y);
                players[i].playerPiece = Instantiate(gm.so_ref.playerPieces[(int)players[i].so_PlayerPiece.playerPiece].playerPieceModel, newPos,transform.rotation);
                players[i].pos = Board.Instance.spots[0].so_Spot.pos;
                players[i].CreatePropertyManager();
                players[i].playerMoney = DataManager.Instance.startingMoney;
            }
        }
    }

    public Player WhoOwnsSpot(soSpot _soSpot)
    {
        foreach (Player p in players)
        {
            //look in each player's property manager,
            // check if their list includes the sospot passed in.
            if (p.propertyManager)
            {
                foreach (PropertyOwnership o in p.propertyManager.listPropertiesOwned)
                {
                    if (o.so_Spot == _soSpot)
                    {
                        return p;
                    }
                }
            }
           
        }

        return null;
    }

    public void PayRent(Player _owner, int _money)
    {
        _owner.ChangeMoneyOnHand(_money);
        players[curPlayer].ChangeMoneyOnHand(-1 * _money);
    }

}
