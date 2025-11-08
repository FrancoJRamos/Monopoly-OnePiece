using UnityEngine;

public class CombatManager : MonoBehaviour
{
    ///<summary>
    /// take two parameters for players and spawn the combat UI 
    /// what needs to be read:
    ///     Player type
    ///     Player stats
    /// </summary>
    /// 

    public static CombatManager instance;

    public Player engagingPlayer;
    public Player defendingPlayer;

    private void Start()
    {
        if (instance != null) 
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }



    public void StartCombat ()
    {
        Debug.Log("<color=green>Combat Started!</color>"); 
        Debug.Log("Player 1 is: <color=blue>" + engagingPlayer.so_PlayerPiece.playerPieceName + "</Color>\n");
        Debug.Log("Player 2 is: <color=orange>" + defendingPlayer.so_PlayerPiece.playerPieceName + "</color>");

        //TODO: Spawn HUD here.
        CanvasManager.Instance.ShowCombatCanvas(engagingPlayer, defendingPlayer);
    }

    public void ChangeEnganging(Player _newPlayer)
    {
        engagingPlayer = _newPlayer;
    }

    public void ChangeDefending(Player _newPlayer)
    { 
        defendingPlayer = _newPlayer;
    }
}
