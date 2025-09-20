using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Setup : MonoBehaviour
{
    public RectTransform grp_PlayerButtons;
    public Button buttonPlay;
    public TMP_Dropdown dropdownDifficulty;
    
    //initiallize the canvas with widgets
    public virtual void InitCanvas()
    {

        //spawn and intiallize the player widgets used on this screen
        for (int i = 0; i < PlayerManager.maxPlayers; i++)
        {
            GameObject obj = Instantiate(Resources.Load("Widgets/" + "wSetup") as GameObject, grp_PlayerButtons);
            wSetup script = obj.GetComponent<wSetup>();
            script.InitWidget(PlayerManager.Instance.players[i]);
        }

        LoadFromDataManager();
    }

    //toggle play button interactability
    protected void SetButtonPlay(bool _active)
    {
        buttonPlay.interactable = _active;
    }
    //play button check using rules: at least 1 human, at least 2 players
    public void CheckForPlayButton()
    {
        int humanPlayers = 0;
        int numActivePlayers = 0;

        foreach (Player p in PlayerManager.Instance.players)    //validate the player type and keep track of the total
        {
            if (p.so_PlayerType.playerType == ePlayerType.human)
            {
                humanPlayers++;
            }
            if (p.so_PlayerType.playerType != ePlayerType.none)
            {
                numActivePlayers++;
            }
        }

        SetButtonPlay(humanPlayers > 0 && numActivePlayers > 1);    //inside conditional returns either true or false and passes it as a value into the SetButtonPlay Method

    }

    public void OnCancelClicked()   //used through UI to go back to previous screen
    {
        Debug.Log("<color=yellow>Cancel Clicked");

        AudioManager.Instance.PlayEffect(eEffect.cancel);
        Destroy(this.gameObject);
    }

    public void OnPlayClicked()     //used through UI to go to the next screen, in this case go to the ingame scene
    {
        Debug.Log("<color=yellow>Play (Setup) Clicked</color>");
        //store all players inside player manager?
        
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        //PlayerManager.Instance.UpdatePlayersForGame();
        SceneLoader.Instance.LoadScene(eScene.inGame);        //load next scene
    }

    public void OnEnvironmentsClicked()     //used through UI to load in the environment select button
    {
        Debug.Log("<color=yellow>Environments Clicked");

        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.ShowCanvasEnvironments();
    }

    public void OnDifficultyChanged(int _value)     //used through UI to update the selected difficulty and store it for use later
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        DataManager.Instance.currentDifficulty = _value;
    }

    public void LoadFromDataManager()   
    {
        dropdownDifficulty.value = DataManager.Instance.currentDifficulty;
    }

    public void OnHouseRulesClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.confirm);
        CanvasManager.Instance.ShowHouseRulesCanvas();
    }
}
