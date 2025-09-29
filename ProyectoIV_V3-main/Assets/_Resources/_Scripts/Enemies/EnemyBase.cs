using RL.PlayerController;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;



public class EnemyBase : HealthComponent
{
    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, data.attackRange);
    }
    public EnemyBaseSO data;
    [SerializeField] public Transform player;
    [SerializeField] private bool cooldownToChase = false;
    protected bool canAttack = false;
    protected bool attacking = false;
    protected bool canMove = false;
    public bool canRotate = true;
    protected bool isNowAttacking = false;
    protected bool hitEnded = false;
    private bool isStunned = false;

    [SerializeField] protected Transform shootpoint;
    [SerializeField] protected Animator anim;
    private float realFireRate;
    private float _doneFireRate = 0;
    [SerializeField] PlayerKunFuRing kunfuRing;
    bool IsSelectedKungFuPoint = false;
    Transform selectedKunfuPoint;
    EnemyBase[] allEnemies;

    [SerializeField] private GameObject _Coin;
    [SerializeField] private GameObject _HealthPickUp;
    public static float s_healthPickUpProbabilty = 25; // 25% de probabilidad de que salga un health pick up al morir.
    public float luckHealthDropMultiplier = 0.7f;
    [SerializeField] private float _minAmountOfCoins = 2;
    [SerializeField] private float _maxAmountOfCoins = 4;
    public static float s_maxAmountOfCoinsMultiplier = 8;

    public static UnityAction OnDeath;


    public IEnumerator StunEnemies(float duration)
    {
        if (isStunned) yield break;
        isStunned =true;
        canMove = false;
        canRotate = false;
        canAttack = false;
        isNowAttacking = false;
        Debug.LogError("StartStunEnemies");
        yield return new WaitForSeconds(duration);
        if(data.hitAnim)anim.SetTrigger("HitEnded");
       
        isStunned = false;
        Attacked();
        canRotate = true;
        canMove = true;
    }
    public override void EnemyGetDamage(float damage, Transform damager, bool melee)
    {
        Debug.LogError("overrideEnemyGetDamage");
        StartCoroutine(StunEnemies(data.damage_StunTime));
        base.EnemyGetDamage(damage, damager, melee);
        
        
    }
    new void Awake()
    {
        SetHealth(data.maxHP);
        SetMaxHealth(data.maxHP);
        base.Awake();
    }
  
    public void CallStartRoom()
    {
        StartRoom();
    }

    protected virtual void StartRoom() 
    {
        canMove = true;
        canAttack = true;
        if (!player) player = GameObject.FindFirstObjectByType<CharacterController>().transform;
        allEnemies = FindObjectsByType<EnemyBase>(FindObjectsSortMode.None);
        kunfuRing = GameObject.FindFirstObjectByType<PlayerKunFuRing>();
        StartCoroutine(CooldownChasePlayer());
        if (data.randomFireRate) realFireRate = Random.Range(data.minFireRate, data.maxFireRate);
        else realFireRate=data.fireRate;
    }

    
    protected override void GetDamageEvent() // si no tiene HitAnimation llamar al override en el script del enemigo y dejarlo vacío o lo que sea
    {
        print("GetDamageeEnemies");
        Attacked();
        anim.SetTrigger("Hit");

    }
    public void HitEnded()
    {
        hitEnded = true;
    }
    IEnumerator GetHitCD()
    {
        if (isStunned)yield break;
        canMove = false;
        canAttack = false;
        isNowAttacking = false;
        yield return new WaitUntil(() => hitEnded); // llamar por animacion
        hitEnded = false;
        canMove = true;
    }
    
    protected virtual void Update()
    {
        if (hasDied)
        {
            isNowAttacking = false;
            canMove = false;
            canAttack = false;
            canRotate = false;
            return;
        }
        if(canMove)ChasePlayer();
        if (canRotate) RotateToPlayer();
    }
    protected virtual IEnumerator CooldownChasePlayer()
    {
        if(data.idleAnim) anim.SetTrigger("Idle");
        cooldownToChase = false;
        yield return new WaitForSeconds(data.waitToChase);
        if (data.idleAnim) anim.SetTrigger("Walk");
        cooldownToChase = true;
    }
    protected bool DetectPlayer()
    {
        if (Vector3.Distance(player.position, this.transform.position) <= data.detectRange)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    protected virtual void ChasePlayer()
    {
        if (!IsSelectedKungFuPoint)
        {
            selectedKunfuPoint=FindNearestAvailablePoint();
            IsSelectedKungFuPoint = true;
        }
        if (IsTooCloseToOtherEnemies())
        {
          //  AvoidOverlapWithOtherEnemies();
        }
        if (cooldownToChase && canMove)
        {
            if (data.walkAnim) anim.SetTrigger("Walk");
            if (!OnRange() && ReachKunfuZone(selectedKunfuPoint))
            {
                if(canRotate)transform.LookAt(player);
                this.transform.position += directionToPlayer() * data.speed * Time.deltaTime;
            }
            else if (OnRange() )
            {
                if(canRotate)transform.LookAt(player);
                if (!attacking) AttackPlayer();
            }
            else if(!OnRange() && !ReachKunfuZone(selectedKunfuPoint))
            {
                if(canRotate)transform.LookAt(selectedKunfuPoint);
                this.transform.position += directionToKunfuPoint() * data.speed * Time.deltaTime;
            }
        }
        
    }
    protected virtual void RotateToPlayer()
    {
        if (!OnRange() && ReachKunfuZone(selectedKunfuPoint))
        {
            transform.LookAt(player);
        }
        else if (OnRange())
        {
            transform.LookAt(player);

        }
        else if (!OnRange() && !ReachKunfuZone(selectedKunfuPoint))
        {
            transform.LookAt(selectedKunfuPoint);
        }
      
    }
    public Transform FindNearestAvailablePoint()
    {
        Vector3 currentPosition = transform.position;
        Transform nearestPoint = null;
        float nearestDistance = Mathf.Infinity;
        int nearestIndex = -1;

        for (int i = 0; i < kunfuRing.points.Length; i++)
        {
            if (!kunfuRing.ocuped[i]) 
            {
                float distance = Vector3.Distance(currentPosition, kunfuRing.points[i].position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestPoint = kunfuRing.points[i];
                    nearestIndex = i;
                }
            }
        }
        if (nearestIndex != -1)
        {
            kunfuRing.ocuped[nearestIndex] = true;
        }
        else // Estar�an todos ocupados por lo que lo mando al m�s cerco , esto se podria mirar si ponemos salas con +8 enemigos o asi para detectar cuantos van 
        //por punto
        {
            nearestPoint = null;
            nearestDistance = Mathf.Infinity;
            for (int i = 0; i < kunfuRing.points.Length; i++)
            {
                float distance = Vector3.Distance(currentPosition, kunfuRing.points[i].position);
                 if (distance < nearestDistance)
            {
                 nearestDistance = distance;
                 nearestPoint = kunfuRing.points[i];
                 nearestIndex = i;
            }
                
            }
        }
        return nearestPoint;
    }
    public bool ReachKunfuZone(Transform point)
    {
        if (Vector3.Distance(point.position, transform.position) >= 2)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    public bool OnRange()
    {
        if (Vector3.Distance(player.position, transform.position) >= data.attackRange)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    protected virtual void AttackPlayer()
    {
        if (isStunned) return;
        if (hasDied) return;
        if (data.attackAnim)anim.SetTrigger("Attack");
        attacking = true;
        canMove = false;
        canAttack = false;
        isNowAttacking = false;
        StartCoroutine(CanAttackPlayer());

    }

    IEnumerator CanAttackPlayer()
    {
        if (data.recoverFromAttackAnim) StartCoroutine(CooldownRecover());

      

        yield return new WaitForSeconds(realFireRate);
        
         if(!data.recoverFromAttackAnim) Attacked();

    }
    public void Attacked()
    {
        if (isStunned) return;
        canAttack = true;
        canMove = true;
        attacking = false;
        canRotate = true;
    }
    protected virtual IEnumerator CooldownRecover()
    {
        anim.SetTrigger("Attack_Recover");
        yield return new WaitForSeconds(data.recover_time);
        Attacked();
        
    }
    protected Vector3 directionToPlayer()
    {
       return (player.position - this.transform.position).normalized;
    }
    protected Vector3 directionToKunfuPoint()
    {
        return (selectedKunfuPoint.position - this.transform.position).normalized;
    }

    private void AvoidOverlapWithOtherEnemies()
    {
        foreach (EnemyBase enemy in allEnemies)
        {
            if (enemy != this && enemy != null) 
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance < 1.5f) 
                {
                    Vector3 directionAwayFromEnemy = (transform.position - enemy.transform.position).normalized;
                    transform.position += directionAwayFromEnemy * data.speed * Time.deltaTime;
                }
            }
        }
    }

    private bool IsTooCloseToOtherEnemies()
    {
        foreach (EnemyBase enemy in allEnemies)
        {

            if (enemy != null && enemy != this && Vector3.Distance(transform.position, enemy.transform.position) < 1.5f)
            {
                return true;
            }
        }
        return false;
    }

    // TODO: ¿SE QUITA?
    //protected override void Die()
    //{        
    //    if (gameObject.GetComponent<EnemyBase>())
    //    {
    //        FindFirstObjectByType<DungeonManager>().OpenDoors(gameObject);
    //    }
    //    Bootstrap.addMoney(Random.Range(1, 4));
    //    Destroy(gameObject);
    //}


    protected override void Die() 
    {    
        base.Die();
        OnDeath?.Invoke();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.GetComponent<CharacterController>())
        {
            HealthComponent collider = other.gameObject.GetComponent<HealthComponent>();
            if (collider != null)
            {
                collider.GetDamage(data.collideDamage);

            }

        }
    }

    public void InstantiateCoinInZone(float zoneRadius, float spawnHeight)
    {

        int realMaxCoins = Mathf.CeilToInt(_maxAmountOfCoins + PlayerDependencies.Instance.playerTotalStats.luck * s_maxAmountOfCoinsMultiplier);

        float randomNumber = Random.Range(_minAmountOfCoins, realMaxCoins);
        for (int i = 0; i < randomNumber; i++)
        {
            Vector3 coinSpawnPos = new Vector3(gameObject.transform.position.x + zoneRadius, 
            gameObject.transform.position.y + spawnHeight, 
            gameObject.transform.position.z + zoneRadius);

            Instantiate(_Coin, coinSpawnPos, Quaternion.identity);
        }
    }

    public void InstantiateHealthPickUp()
    {
        float randomNum = Random.Range(0, 100);

        float healthDropChance = s_healthPickUpProbabilty + PlayerDependencies.Instance.playerTotalStats.luck * luckHealthDropMultiplier;


        if (randomNum <= healthDropChance)
        {
            Vector3 spawnPos = gameObject.transform.position;
            spawnPos.y = 0.082f;
            Instantiate(_HealthPickUp, spawnPos, Quaternion.identity);
        }
    }
}
