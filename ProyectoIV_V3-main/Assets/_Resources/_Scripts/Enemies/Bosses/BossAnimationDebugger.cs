using TMPro;
using UnityEngine;

public class BossAnimationDebugger : MonoBehaviour
{
    [Header("References")]
    [SerializeField] BossBase boss;
    [SerializeField] Animator animator;

    [Header("UI Outputs")]
    [SerializeField] TextMeshProUGUI animatorStateText;
    [SerializeField] TextMeshProUGUI attackInfoText;

    

    private string GetCurrentStateName(Animator anim)
    {
        if (anim.runtimeAnimatorController == null)
            return "NO CONTROLLER";

        AnimatorStateInfo info = anim.GetCurrentAnimatorStateInfo(0);

        if (info.IsName("_Idle")) return "_Idle";
        if (info.IsName("_AttackChoose")) return "_AttackChoose";
        if (info.IsName("_PreAttack_Empty")) return "_PreAttack_Empty";
        if (info.IsName("_Attack_Empty")) return "_Attack_Empty";
        if (info.IsName("_PostAttack_Empty")) return "_PostAttack_Empty";

        return $"Playing: {info.shortNameHash}";
    }

    private string GetAttackName(int index)
    {
        return index switch
        {
            0 => "Piedra",
            1 => "Papel",
            2 => "Tijeras",
            _ => "Ninguno"
        };
    }
}
