using UnityEngine;
public class playerCombatRoleComponent: MonoBehaviour
{
    public PlayerCombatRole myCombatRoleEnum;
    public PlayerCombatResponse myResponseEnum;

    public void ChangeCombatResponseToEvade()
    {
        myResponseEnum = PlayerCombatResponse.evade;
    }

    public void ChangeCombatResponseToDefend()
    {
        myResponseEnum = PlayerCombatResponse.defend;
    }
}
