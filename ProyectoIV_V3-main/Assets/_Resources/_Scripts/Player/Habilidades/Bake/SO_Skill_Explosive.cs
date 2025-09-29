using RL.PlayerController;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "SO_Skill_Explosive", menuName = "Scriptable Objects/Habilidades/SO_Skill_Explosive")]
public class SO_Skill_Explosive : SO_Habilidades
{
    public SOPlayerProjectile projectileData;
    public SOPlayerTotalStats totalStats;


    public Vector3 AreaSize;
    public float AddAreaDamage;
    public LayerMask damageMask;

    public override void OnActive()
    {
        projectileData.OnImpact += Explosion;
    }

    public override void OnUnactive()
    {
        projectileData.OnImpact -= Explosion;
    }

    public void Explosion(IProjectile data,Vector3 Position, Collider Affected)
    {
        Debug.Log("Esplosive");

        Collider[] hits = Physics.OverlapBox(
            Position,
            AreaSize * 0.5f,
            Quaternion.identity,
            damageMask
        );

        foreach (Collider hit in hits)
        {
            HealthComponent healthComponent;
            bool IsHealthComponent = hit.gameObject.TryGetComponent<HealthComponent>(out healthComponent);
            if (!IsHealthComponent) return;
            healthComponent.EnemyNOKNOBACKDamage(Mathf.CeilToInt(AttackExplosiveDamage()));
        }
        Debug.Log("Explosion dañó a " + hits.Length + " enemigos. Haciendo un daño de " + AttackExplosiveDamage());
    }

    public float AttackExplosiveDamage()
    {
        float baseDamage = (totalStats.DamageRangeBase + AddAreaDamage);
        float totalDamage = ((baseDamage + (baseDamage * (totalStats.damageAddPercentage / 100))) * totalStats.DamageMultiply)/2f;

        return totalDamage;
    }
}
