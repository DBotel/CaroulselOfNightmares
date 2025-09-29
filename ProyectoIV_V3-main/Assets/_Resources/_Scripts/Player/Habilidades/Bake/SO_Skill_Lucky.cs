using RL.PlayerController;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_Skill_Lucky", menuName = "Scriptable Objects/Habilidades/SO_Skill_Lucky")]
public class SO_Skill_Lucky : SO_Habilidades
{
    public SOPlayerTotalStats totalStats;

    public override void OnActive()
    {
        totalStats.luck += 2;
    }

    public override void OnUnactive()
    {
        totalStats.luck -= 2;
    }

}
