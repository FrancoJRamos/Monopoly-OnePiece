using UnityEngine;

public class SetupCombat : Setup
{
    ///<summary>
    /// inheriting from the Setup class, 
    /// initiallize the combat setup screen to display the first two players(combat is always between two players), 
    /// allow a user to change their characters and start a round of combat,
    /// enable the start combat button to be pressed if there are two instances of players
    /// 
    /// For Combat preparation 
    /// expect a character type (luffy, roger, etc.)
    /// expect a player type (human or ai)
    /// </summary>

    private void Start()
    {
        InitCanvas();//TODO: remove start method once this canvas is added to Front End
    }

    public override void InitCanvas()   //called from CanvasManager
    {
        //spawn and intiallize the player widgets used on this screen
        for (int i = 0; i < 2; i++) //go for two iterations
        {
            GameObject obj = Instantiate(Resources.Load("Widgets/" + "wSetup") as GameObject, grp_PlayerButtons);
            wSetup script = obj.GetComponent<wSetup>();
            script.InitWidget(PlayerManager.Instance.players[i]);
        }

        LoadFromDataManager();
    }

    public void OnCombatStartClicked()
    {
        CombatManager.instance.engagingPlayer = PlayerManager.Instance.players[0];
        CombatManager.instance.defendingPlayer = PlayerManager.Instance.players[1];

        CombatManager.instance.StartCombat();
    }
}

