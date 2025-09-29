using UnityEngine;
using Gaskellgames;
using System.Collections.Generic;

namespace RL.PlayerController
{
    [CreateAssetMenu(fileName = "SOPlayerStats", menuName = "Scriptable Objects/SOPlayerStats")]
    public class SOPlayerTotalStats : SOStatsTable
    {
        [SerializeField, ReadOnly]
         public PlayerDependencies Dependencies;
        public List<SOStatsTable> StatsList;

        // Curva Sigmoidea
        public float AttackRangeSpeed()
        {
            float baseSpeed = (attackRangeSpeedBase + attackRangeSpeedFlatAdd) * attackRangeSpeedMultiply;
            float totalSpeed = Mathf.Clamp(baseSpeed, 0.1f, attackRangeSpeedClamp);

            float attackTime = Mathf.Max(2 / totalSpeed, 0.005f);

            return attackTime;
        }

        public float AttackMeleeSpeed()
        {
            float baseSpeed = (attackMeeleSpeedBase + attackMeeleSpeedFlatAdd) * attackMeeleSpeedMultiply;
            float totalSpeed = Mathf.Clamp(baseSpeed, 0.1f, attackMeeleSpeedClamp);

            float attackTime = Mathf.Max(2 / totalSpeed, 0.005f);

            //Debug.Log($"El attack Speed del meele es {attackTime}");

            return attackTime;
        }

        // Curva Sigmoidea
        public float AttackRangeDamage()
        {
            float baseDamage = (damageRangeBase + damageFlatRangeAdd) ;
            float totalDamage = (baseDamage + (baseDamage * (damageAddPercentage / 100))) * damageMultiply;

            return totalDamage;
        }

        public float AttackMeeleDamage()
        {
            float baseDamage = (damageMeeleBase + damageFlatMeeleAdd);
            float totalDamage = (baseDamage + (baseDamage * (damageAddPercentage / 100))) * damageMultiply;

            return totalDamage;
        }


        public float SpeedModify()
        {
            return Mathf.Clamp(movement, 0.1f, movementClamp);
        }

        private void OnValidate()
        {
            if (Dependencies == null) return;
            if (Dependencies.playerHealthComponent.GetMaxHealth() != healthMax)
            {
                Dependencies.playerHealthComponent.SetMaxHealth(healthMax);
            }


            SOPlayerProjectile projectileData = Dependencies.playerProjectile;

            if (projectileData.Speed != projectileSpeed)
            {
                projectileData.Speed = projectileSpeed;
            }

            if (projectileData.Range != projectileRange)
            {
                projectileData.Range = projectileRange;
            }

            if (projectileData.Duration != projectileDuration)
            {
                projectileData.Duration = projectileDuration;
            }

            if (projectileData.Damage != AttackRangeDamage())
            {
                projectileData.Damage = AttackRangeDamage();
            }
        }

        void OnEnable() {
            healthMax = 100;
            damageAddPercentage = 0;    
        }

    }
}
