using UnityEngine;

namespace RL.PlayerController
{
    [CreateAssetMenu(fileName = "StatsTable", menuName = "Scriptable Objects/StatsTable")]
    public class SOStatsTable : ScriptableObject, ICharacterStats
    {
        [Header("Daño")]
        [SerializeField] public float damageRangeBase = 0f;
        [SerializeField] public float damageMeeleBase = 0f;
        [SerializeField] public float damageFlatRangeAdd = 0f;
        [SerializeField] public float damageFlatMeeleAdd = 0f;
        [SerializeField] public float damageMultiply = 0f;
        [SerializeField] public float damageAddPercentage = 0f;

        [Header("Velocidad de ataque")]
        [SerializeField] public float attackRangeSpeedBase = 0f;
        [SerializeField] public float attackMeeleSpeedBase = 0f;
        [SerializeField] public float attackRangeSpeedFlatAdd = 0f;
        [SerializeField] public float attackMeeleSpeedFlatAdd = 0f;
        [SerializeField] public float attackRangeSpeedMultiply = 0f;
        [SerializeField] public float attackMeeleSpeedMultiply = 0f;
        [SerializeField] public float attackRangeSpeedClamp = 5f;
        [SerializeField] public float attackMeeleSpeedClamp = 5f;

        [Header("Colisionadores de ataque")]
        [SerializeField] public float colliderRangeWidth = 0f;
        [SerializeField] public float colliderRangeHeight = 0f;
        [SerializeField] public float colliderMeeleWidth = 0f;
        [SerializeField] public float colliderMeeleHeight = 0f;

        [Header("Proyectiles")]
        [SerializeField] public float projectileQuantity = 0f;
        [SerializeField] public float projectileDuration = 0f;
        [SerializeField] public float projectileSpeed = 5f;
        [SerializeField] public float projectileRange = 5f;

        [Header("Vida")]
        [SerializeField] public float healthMax = 0f;
        [SerializeField] public float resistence = 0f;
        [SerializeField] public float vulnerabilityAddTime = 0f;

        [Header("Movimiento")]
        [SerializeField] public float movement = 0f;
        [SerializeField] public float movementClamp = 2f;

        [Header("Extras")]
        [SerializeField] public float luck;

        // Implementación de la interfaz ICharacterStats
        public float DamageRangeBase { get => damageRangeBase; set => damageRangeBase = value; }
        public float DamageMeeleBase { get => damageMeeleBase; set => damageMeeleBase = value; }
        public float DamageFlatRangeAdd { get => damageFlatRangeAdd; set => damageFlatRangeAdd = value; }
        public float DamageFlatMeeleAdd { get => damageFlatMeeleAdd; set => damageFlatMeeleAdd = value; }
        public float DamageMultiply { get => damageMultiply; set => damageMultiply = value; }
        public float DamageAddPercentage { get => damageAddPercentage; set => damageAddPercentage = value; }

        public float AttackRangeSpeedBase { get => attackRangeSpeedBase; set => attackRangeSpeedBase = value; }
        public float AttackMeeleSpeedBase { get => attackMeeleSpeedBase; set => attackMeeleSpeedBase = value; }
        public float AttackRangeSpeedFlatAdd { get => attackRangeSpeedFlatAdd; set => attackRangeSpeedFlatAdd = value; }
        public float AttackMeeleSpeedFlatAdd { get => attackMeeleSpeedFlatAdd; set => attackMeeleSpeedFlatAdd = value; }
        public float AttackRangeSpeedMultiply { get => attackRangeSpeedMultiply; set => attackRangeSpeedMultiply = value; }
        public float AttackMeeleSpeedMultiply { get => attackMeeleSpeedMultiply; set => attackMeeleSpeedMultiply = value; }
        public float AttackRangeSpeedClamp { get => attackRangeSpeedClamp; set => attackRangeSpeedClamp = value; }
        public float AttackMeeleSpeedClamp { get => attackMeeleSpeedClamp; set => attackMeeleSpeedClamp = value; }

        public float ColliderRangeWidth { get => colliderRangeWidth; set => colliderRangeWidth = value; }
        public float ColliderRangeHeight { get => colliderRangeHeight; set => colliderRangeHeight = value; }
        public float ColliderMeeleWidth { get => colliderMeeleWidth; set => colliderMeeleWidth = value; }
        public float ColliderMeeleHeight { get => colliderMeeleHeight; set => colliderMeeleHeight = value; }

        public float ProjectileQuantity { get => projectileQuantity; set => projectileQuantity = value; }
        public float ProjectileDuration { get => projectileDuration; set => projectileDuration = value; }
        public float ProjectileSpeed { get => projectileSpeed; set => projectileSpeed = value; }
        public float ProjectileRange { get => projectileRange; set => projectileRange = value; }

        public float HealthMax { get => healthMax; set => healthMax = value; }
        public float Resistence { get => resistence; set => resistence = value; }
        public float VulnerabilityAddTime { get => vulnerabilityAddTime; set => vulnerabilityAddTime = value; }

        public float Movement { get => movement; set => movement = value; }
        public float MovementClamp { get => movementClamp; set => movementClamp = value; }

        public float Luck {  get => luck; set => luck = value; }
    }
}
