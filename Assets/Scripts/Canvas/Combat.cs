using UnityEngine;

public class Combat : MonoBehaviour
{
    ///<summary>
    /// Behaviors:
    /// Initialize a canvas using two player infos passed in from combat manager
    /// Objects to initillize per player
    ///     name
    ///     hp
    ///     atk
    ///     def
    ///     evade
    ///     Options
    /// Update who is the active player
    /// Display Options to player based on phase (aggresion or response)
    ///     During Aggresion:
    ///     Attack
    ///     Card
    ///     During Response:
    ///     Defend
    ///     Evade
    /// </summary>
    /// 

    [SerializeField] GameObject toggle;
    public void InitiallizeCanvas (Player aggresor, Player defender)
    {

    }
}
