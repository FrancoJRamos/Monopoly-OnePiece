using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;
    public Player[] players;
    public const int maxPlayers = 4;
    //[SerializeField] private GameObject playButton;
    public bool arePlayersCreated = false;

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

    public void SetCurrentPlayer(Player _player)
    {
        //make current player current player
    }
}
