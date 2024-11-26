using UnityEngine;

public class Manage : MonoBehaviour
{
    public RectTransform grpManageInfo;
    public void InitCanvas()
    {
        PlayerManager pm = PlayerManager.Instance;

        foreach (Player p in pm.players)
        {
            if(p.so_PlayerType.playerType != ePlayerType.none)
            {
                WmanagePlayerInfo scr = Instantiate(Resources.Load("Widgets/" + "wManageInfo") as GameObject, grpManageInfo).GetComponent<WmanagePlayerInfo>();
                scr.InitWidget(p);
            }
        }
    }

    public void OnReturnClicked()
    {
        AudioManager.Instance.PlayEffect(eEffect.cancel);
        CanvasManager.Instance.hud.ChangeCanvasAlpha(1f);
        Destroy(this.gameObject);
    }
}
