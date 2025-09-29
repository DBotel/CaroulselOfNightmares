using RL.PlayerController;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_Skill_QuickHit", menuName = "Scriptable Objects/Habilidades/SO_Skill_QuickHit")]
public class SO_Skill_QuickHit : SO_Habilidades
{
    public SOPlayerTotalStats totalStats;
    public override void OnActive()
    {
        totalStats.AttackMeeleSpeedFlatAdd += 1.0f;
        totalStats.AttackMeeleSpeedMultiply += 1.0f;
        totalStats.damageMultiply -= 0.3f;
        totalStats.damageFlatMeeleAdd -= 0.5f;
    }

    public override void OnUnactive()
    {
        totalStats.AttackMeeleSpeedFlatAdd -= 1.0f;
        totalStats.AttackMeeleSpeedMultiply -= 1.0f;
        totalStats.damageMultiply += 0.3f;
        totalStats.damageFlatMeeleAdd += 0.5f;
    }

}
