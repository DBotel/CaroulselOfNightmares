using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemigoBaseSO", menuName = "CREAR ENEMIGOS/EnemigoBaseSO")]
public class EnemyBaseSO : ScriptableObject
{

    public enum EnemyType
    {
        Canon = 0,
        Monociclo = 1,
        Globo = 2,
        Mortero = 3,
    }
    [Header("Type of Enemy")]
    public EnemyType type;

    [Header("HP")]
    public float maxHP;
    public float damage_StunTime;

    [Header("Attack Settings")]
    public float attackRange;
    public float fireRate;
    public bool randomFireRate;
    public float minFireRate;
    public float maxFireRate;
    public float bulletSpeed;
    public float bulletDamage;
    public GameObject bulletPrefab;

    [Header("Default Settings")]
    public float detectRange;
    public float speed;
    public float waitToChase;
    public float collideDamage;

    [Header("Baloon Specific Settings")]
    public float baloon_explosionRange;
    public float baloon_explosionTime;
    public float baloon_explosionDamage;
    public float baloon_hitDamage;


    [Header("Monocicle Specific Settings")]
    public float monocicle_velocityAttack;
    public float monocicle_timeToAttack;
    public float monocicle_attackDamage;
    

    [Header("Morter Specific Settings")]
    public float morter_bulletVelocity;
    public float morter_bulletShotVelocity;
    public float morter_bulletLandVelocity;
    public float morter_bulletTimePreLand;
    public float morter_bulletTimeToLand;
    public float morter_bulletDamage;

    [Header("Animator Settings")]
    public bool recoverFromAttackAnim;
    public float recover_time;
    public bool attackAnim;
    public bool walkAnim;
    public bool hitAnim;
    public bool idleAnim;

}
