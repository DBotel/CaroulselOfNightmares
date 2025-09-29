using UnityEngine;

public class boss_get_damage : HealthComponent
{
    [SerializeField] BossBase boss;

    public override void EnemyGetDamage(float damage, Transform damager, bool melee)
    {
        boss.EnemyGetDamage(damage, damager, melee);
        Debug.LogError("Boss RECIBE DAÑO");
        //base.EnemyGetDamage(damage, damager, melee);
    }
}
