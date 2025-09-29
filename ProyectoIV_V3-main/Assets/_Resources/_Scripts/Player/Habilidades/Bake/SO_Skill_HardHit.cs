using RL.PlayerController;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_Skill_HardHit", menuName = "Scriptable Objects/Habilidades/SO_Skill_HardHit")]
public class SO_Skill_HardHit : SO_Habilidades
{
    public SOPlayerTotalStats totalStats;
    public override void OnActive()
    {
        totalStats.attackMeeleSpeedMultiply -= 0.4f;
        totalStats.AttackRangeSpeedMultiply -= 0.4f;
        totalStats.damageMultiply += 0.6f;

        totalStats.damageFlatMeeleAdd += 3f;
        totalStats.damageFlatRangeAdd += 6f;
    }

    public override void OnUnactive()
    {
        totalStats.attackMeeleSpeedMultiply += 0.4f;
        totalStats.AttackRangeSpeedMultiply += 0.4f;
        totalStats.damageMultiply -= 0.6f;

        totalStats.damageFlatMeeleAdd -= 3f;
        totalStats.damageFlatRangeAdd -= 6f;
    }

}
