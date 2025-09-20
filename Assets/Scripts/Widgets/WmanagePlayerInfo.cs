using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WmanagePlayerInfo : MonoBehaviour
{

    [Header("Piece Info")]
    [SerializeField] private Image imagePlayerPiece;
    [SerializeField] private Image imageManageBG;
    [SerializeField] private Image imageScrollProperties;
    [SerializeField] private TMP_Text textMoney, textBounty;
    [SerializeField] private TMP_Text textHP, textATK, textDEF, textEVADE;
    [Header("Inventory Info")]
    [SerializeField] private RectTransform grp_PropertiesOwned;
    [SerializeField] private RectTransform grp_CardsOwned;
    //Card Info
    //TODO: add list of card ownership here

    public void InitWidget(Player p)
    {
        
        imagePlayerPiece.sprite = p.so_PlayerPiece.playerPieceArtDeActive;
        imageManageBG.color = p.so_PlayerPiece.playerPieceColor;
        imageScrollProperties.color = p.so_PlayerPiece.playerPieceColor;
        textMoney.text = p.playerMoney.ToString();
        textBounty.text = p.playerBounty.ToString();
        textHP.text = p.playerCurrentHp.ToString();
        textATK.text = p.playerAtkAugment.ToString();
        textDEF.text = p.playerDefAugment.ToString();
        textEVADE.text = p.playerEvadeAugment.ToString();

        int propertiesCount=0;
        foreach (PropertyOwnership o in p.propertyManager.listPropertiesOwned)
        {
            WmanageInventoryProperty scr = Instantiate(Resources.Load("Widgets/" + "wManageInventory_Property") as GameObject, grp_PropertiesOwned).GetComponent<WmanageInventoryProperty>();
            scr.InitWidget(o);
            propertiesCount++;
        }
        grp_PropertiesOwned.sizeDelta = new Vector2((210*propertiesCount), 200);

        //all cards owned by player
    }

}
