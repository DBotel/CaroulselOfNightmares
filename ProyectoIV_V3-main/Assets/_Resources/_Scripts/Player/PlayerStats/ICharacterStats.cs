using UnityEngine;

namespace RL.PlayerController
{
    public interface ICharacterStats
    {
        float DamageRangeBase { get; set; }
        float DamageMeeleBase { get; set; }
        float DamageFlatRangeAdd { get; set; }
        float DamageFlatMeeleAdd { get; set; }
        float DamageMultiply { get; set; }
        float DamageAddPercentage { get; set; }

        float AttackRangeSpeedBase { get; set; }
        float AttackMeeleSpeedBase { get; set; }
        float AttackRangeSpeedFlatAdd { get; set; }
        float AttackMeeleSpeedFlatAdd { get; set; }
        float AttackRangeSpeedMultiply { get; set; }
        float AttackMeeleSpeedMultiply { get; set; }
        float AttackRangeSpeedClamp { get; set; }
        float AttackMeeleSpeedClamp { get; set; }

        float ColliderRangeWidth { get; set; }
        float ColliderRangeHeight { get; set; }

        float ColliderMeeleWidth { get; set; }
        float ColliderMeeleHeight { get; set; }

        float ProjectileQuantity { get; set; }
        float ProjectileDuration { get; set; }
        float ProjectileSpeed { get; set; }
        float ProjectileRange { get; set; }

        float HealthMax { get; set; }
        float Resistence { get; set; }
        float VulnerabilityAddTime { get; set; }

        float Movement { get; set; }
        float MovementClamp { get; set; }

        float Luck {  get; set; }
    }
}
