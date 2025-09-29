    using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RL.PlayerController;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEngine.VFX;
using UnityEngine.UI;

public class BossBase : HealthComponent
{
    [Header("Settings")]
    [SerializeField] float fireRate;
    [SerializeField] Animator anim;
    [SerializeField] Transform player;
    [SerializeField] PC_Controller playerScript;

    [Header("Animator Overrides")]
    [SerializeField] AnimatorOverrideController sisorsAnimator;
    [SerializeField] AnimatorOverrideController paperAnimator;
    [SerializeField] AnimatorOverrideController stoneAnimator;

    [Header("Boss Attack Settings - Piedra")]
    [SerializeField] float piedra_damage;
    [SerializeField] float piedra_riseSpeed;
    [SerializeField] float piedra_trackTime;
    [SerializeField] float piedra_fallSpeed;
    [SerializeField] float piedra_fallDuration;
    [SerializeField] Collider piedra_damageCollider;
    [SerializeField] private float piedra_StunTime = 2;
    [SerializeField] float piedra_maxHeight = 0.5f;
    bool stoneDamage =false;

    [Header("Boss Attack Settings - Papel")]
    [SerializeField] float papel_projectileSpeed;
    [SerializeField] float papel_bulletDamage;
    [SerializeField] GameObject paperProjectilePrefab;
    [SerializeField] List<Transform> shootpoints_paper;


    [Header("Boss Attack Settings - Tijeras")]
    [SerializeField] float tijera_damage;
    [SerializeField] float tijera_chargeTime;
    [SerializeField] float tijera_dashSpeed;
    [SerializeField] float tijera_dashDuration;
    [SerializeField] private LayerMask dashCollisionLayers;
    [SerializeField] private float dashRayLength = 1.5f;
    [SerializeField] private Transform originalPlayerParent;
    [SerializeField] private float tijera_StunTime = 2;
    bool sisorsDamage = false;


    [Header("Room Limit Settings")]
    [SerializeField] BoxCollider roomBounds;

    [Header("Scissor VFX")]
    [SerializeField] private TrailRenderer _scissorsTrail;
    [SerializeField] private VisualEffect _scissorsDashVFX;

    [Header("Rock VFX")]
    [SerializeField] private VisualEffect _rockSmokeVFX;
    [SerializeField] private VisualEffect _rockDebrisVFX;
    [SerializeField] private VisualEffect _rockFallingVFX;
    
    [SerializeField] public Scrollbar healthScrollbar;

    Rigidbody _rb;
    float _fireRate;
    bool _attacking;
    bool attacked = false;
    int attackType;
    int lastAttackType = -1;
    float startHeight;
    float idleClipDuration = 1f;
    bool waitToDamage=false;

    float stoneElapsed;
    float sisorElapsed;
    float paperElapsed;
    Vector3 stoneVelocity;
    Vector3 sisorDirection;
    Vector3 paperVelocity;
    bool paperShot;

    public bool waitToStart;
    enum AttackState { Idle, AttackChoose, PreAttack, Attacking, PostAttack, End }
    AttackState currentState = AttackState.Idle;

    public int CurrentAttackType => attackType;
    public string CurrentAttackState => currentState.ToString();

    public bool finalROM;
    
    [SerializeField] Collider damagerCollider;

    public override void EnemyGetDamage(float damage, Transform damager, bool melee)
    {
        /*
        if (waitToDamage) return;
        waitToDamage = true;
        StartCoroutine(AntiSpamAttacks());*/
        Debug.LogError("BossHasBeenDamaged");
        base.EnemyGetDamage(damage, damager, melee);
        UpdateScrollbar();
        if (GetHealth()<=0)
        {
            Die();
        }
    }

    protected override void Die()
    {
        if (hasDied) return;
        base.DieAnimation();
        DungeonManager dungeonManager = FindFirstObjectByType<DungeonManager>();
        dungeonManager.bossesDied++;
        Debug.LogError("Sumas 1");
        if(dungeonManager.bossesDied >= dungeonManager.bossesToDie)
        {
            Debug.LogError("Has sumado uno y has conseguido lo necesario");

            Bootstrap.dungeonLevel++;
            StartCoroutine(WaitForDieAnimation());
        }
        hasDied = true;
        
        healthScrollbar.enabled = false;
        //base.Die();
    }
    public IEnumerator WaitForDieAnimation()
    {
        // 1. Esperar animación de muerte
        yield return new WaitForSeconds(1.6f);
        Debug.LogError("Iniciando cambio de escena según nivel de mazmorra");

        // 2. Mostrar pantalla de victoria o transición
        DungeonManager dungeonManager = FindFirstObjectByType<DungeonManager>();
        GameObject winScreen = Instantiate(dungeonManager.winScreen, Vector3.zero, Quaternion.identity);

        // 3. Esperar pantalla de victoria
        yield return new WaitForSeconds(4f);
        // 3. Destruir pantalla de victoria y cargar pantalla de carga
        Debug.LogError("Carga");
        GameObject loadScreen = Instantiate(dungeonManager.loadScreen, Vector3.zero, Quaternion.identity);
        Destroy(winScreen);
        
        
        // 4. Determinar la escena objetivo según el nivel
        int level = Bootstrap.dungeonLevel; // 0, 1 o 2
        string[] scenes = { "DungeonGeneratorNight1", "DungeonGeneratorNight2", "DungeonGeneratorNight3" };
        string nextScene = scenes[Mathf.Clamp(level, 0, scenes.Length - 1)];
        yield return new WaitForSeconds(5f);
        if(Bootstrap.dungeonLevel == 3)
        {
            Bootstrap.dungeonLevel = 0;
            SceneManager.LoadScene("Main Menu");
        }
        else
        {
            Debug.LogError("Carga");
            SceneManager.LoadScene(nextScene, LoadSceneMode.Single);
            Debug.LogError("Carga");
        }

        // 5. Carga asíncrona de la nueva escena (Single), para evitar bloqueos en frame

    }
    IEnumerator AntiSpamAttacks()
    {
        yield return new WaitForSeconds(0.9f);
        waitToDamage=false;
    }
    
    private void UpdateScrollbar()
    {
        if (healthScrollbar != null)
        {
            float healthRatio = GetHealth() / GetMaxHealth();
            healthScrollbar.size = healthRatio;
        }
    }
    void Start()
    {
        
       // if(waitToStart) healthScrollbar = GameObject.FindObjectsByType<BossCanvas2>().GetComponent<Scrollbar>();
        _rb = GetComponent<Rigidbody>();
        player = FindObjectOfType<PC_InputsController>().transform;
        player = GameObject.FindAnyObjectByType<PC_InputsController>().transform;
        _player = player.gameObject;
        _scissorsTrail.enabled = false;
        _rockSmokeVFX.Stop();
        _rockDebrisVFX.Stop();
        _rockFallingVFX.Stop();
        _scissorsDashVFX.Stop();
        if (!waitToStart)
        {
            EndAttack();
            PrepareAttack();
        }
        else
        {
            StartCoroutine(DelayedStart());
        }
        
        startHeight=transform.position.y;

        /*
        foreach (var clip in anim.runtimeAnimatorController.animationClips)
        {
            if (clip.name == "_Idle")
            {
                idleClipDuration = clip.length;
                break;
            }
        }*/
        playerScript=player.GetComponent<PC_Controller>();

        playerDashRayLength = dashRayLength;
    }
    float normalSpeed;
    IEnumerator DelayedStart()
    {
        normalSpeed = anim.speed;
        anim.speed = anim.speed / 2;
        yield return new WaitForSeconds(4);
        waitToStart=false;
        anim.speed = normalSpeed;
        EndAttack();
        PrepareAttack();

    }
    void Update()
    {
        if(hasDied) return;
        if (playerLocked)
        {
            playerScript._canDash = false;
            playerScript._canMeleeAttack = false;
            playerScript._canMove = false;
            player.GetComponent<PlayerMoveController>().isLockingInput = true;
        }
        if (currentState == AttackState.Idle || currentState == AttackState.AttackChoose)
        {
            Vector3 idleMove = new Vector3(Mathf.Sin(Time.time * 3f), 0f, Mathf.Cos(Time.time * 3f)) * 1.5f;
            MoveBoss(idleMove);
            LookAtPlayer();
        }

        if ((attackType == 1 || attackType == 2) && currentState == AttackState.PreAttack)
        {
            LookAtPlayer();
        }
        if (!_attacking && !waitToStart)
        {
            _fireRate -= Time.deltaTime;
            if (_fireRate <= 0)
            {
                PrepareAttack();
            }

            MoveBoss(new Vector3(Mathf.Sin(Time.time * 3f), 0f, Mathf.Cos(Time.time * 3f)) * 1.5f);
            LookAtPlayer();
        }
        else
        {
            switch (attackType)
            {
                case 0: StoneAttackLogic(); break;
                case 1: PaperAttackLogic(); break;
                case 2: ScissorsAttackLogic(); break;
            }
        }
        if (retreatingAfterHit)
        {
            Vector3 retreatMove = Vector3.MoveTowards(_rb.position, scissorsRetreatTarget, tijera_dashSpeed * 0.2f * Time.deltaTime);
            _rb.MovePosition(retreatMove);
            _scissorsTrail.enabled = false;

            if (Vector3.Distance(_rb.position, scissorsRetreatTarget) < 0.05f)
            {
                retreatingAfterHit = false;
            }
        }
        
        if(Input.GetKeyDown(KeyCode.Space)) Debug.LogError(_piedritaFallDuration);
    }

    void PrepareAttack()
    {
        attackType = Random.Range(0, 3);
        if (attackType == lastAttackType) { PrepareAttack(); return; }
        lastAttackType = attackType;

        _attacking = true;
        currentState = AttackState.AttackChoose;

        switch (attackType)
        {
            case 0:
                anim.runtimeAnimatorController = stoneAnimator;
                stoneElapsed = 0f; // Reinicio necesario
                break;
            case 1: anim.runtimeAnimatorController = paperAnimator; break;
            case 2: anim.runtimeAnimatorController = sisorsAnimator; break;
        }

        anim.Play("_AttackChoose", 0, 0);
        StartCoroutine(WaitForAnimEndThen(() => StartAttack()));
    }

    void StartAttack()
    {
        currentState = AttackState.PreAttack;
        anim.SetTrigger("PreAttack");
    }

    IEnumerator WaitForAnimEndThen(System.Action callback)
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitUntil(() => IsCurrentAnimFinished(anim));
        callback.Invoke();
    }

    bool IsCurrentAnimFinished(Animator animator)
    {
        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        return info.normalizedTime >= 1f && !animator.IsInTransition(0);
    }

    void EndAttack()
    {
        damagerCollider.enabled = true;
        piedra_damageCollider.enabled = false;
        anim.SetTrigger("EndAttack");
        _attacking = false;
        currentState = AttackState.Idle;
        //_fireRate = GetClipLength("_Idle");
        //_fireRate = idleClipDuration;
        _fireRate = 4;
        stoneElapsed = 0;
        sisorElapsed = 0;
        paperElapsed = 0;
        stoneVelocity = Vector3.zero;
        currentStonePhase = StonePhase.None;
        paperShot = false;
    }

    float GetClipLength(string name)
    {
        foreach (var clip in anim.runtimeAnimatorController.animationClips)
        {
            if (clip.name == name)
                return clip.length;
        }
        return 0.5f;
    }

    void LookAtPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    // --- Piedra ---
    enum StonePhase { None, Rising, Tracking, Falling }
    StonePhase currentStonePhase = StonePhase.None;


    private float _piedritaFallDuration;
    void StoneAttackLogic()
    {
        if (currentState == AttackState.PreAttack && IsCurrentAnimFinished(anim))
        {
            damagerCollider.enabled = false;
            currentState = AttackState.Attacking;
            currentStonePhase = StonePhase.Rising;
            stoneElapsed = 0f;
            stoneVelocity = Vector3.up * piedra_riseSpeed;

            Vector3 lookDir = (player.position - transform.position).normalized;
            lookDir.y = 0f;
            transform.rotation = Quaternion.LookRotation(lookDir);
        }
        else if (currentState == AttackState.Attacking)
        {
            stoneElapsed += Time.deltaTime;

            switch (currentStonePhase)
            {
                case StonePhase.Rising:
                    damagerCollider.enabled = false;
                    attacked = false;
                    if(!stoneDamage) stoneDamage = true;
                    if (_rb.position.y < piedra_maxHeight)
                    {
                        MoveBoss(stoneVelocity);
                    }
                    else
                    {
                        Debug.LogError("Boss Height : " + _rb.position.y);
                    }
                    
                    if (stoneElapsed >= 0.2f) 
                    {
                        currentStonePhase = StonePhase.Tracking;
                        stoneElapsed = 0f;
                    }
                    break;

                case StonePhase.Tracking:
                    Vector3 target = new Vector3(player.position.x, _rb.position.y, player.position.z);
                    Vector3 move = Vector3.MoveTowards(_rb.position, target, piedra_riseSpeed * Time.deltaTime);
                    _rb.MovePosition(move);
                    transform.LookAt(target);

                    if (stoneElapsed >= piedra_trackTime)
                    {
                        currentStonePhase = StonePhase.Falling;
                        stoneElapsed = 0f;
                        anim.SetTrigger("Attack");
                    }
                    break;

                    
                case StonePhase.Falling:
                    _piedritaFallDuration+= Time.deltaTime;
                    MoveBoss(Vector3.down * piedra_fallSpeed,0.75f);
                    if (stoneElapsed >= piedra_fallDuration-0.95f && !attacked)
                    {
                        
                        attacked = true;
                        Debug.LogError("AHORA");
                        piedra_damageCollider.enabled = true;
                        _rockSmokeVFX.Play();
                        _rockDebrisVFX.Play();
                        _rockFallingVFX.Play();
                        CameraShake.ShakeLow();
                    }
                    if (stoneElapsed >= piedra_fallDuration-0.05f)
                    {
                        _rockSmokeVFX.Stop();
                        _rockDebrisVFX.Stop();
                        _rockFallingVFX.Stop();
                        piedra_damageCollider.enabled = false;
                        damagerCollider.enabled = true;
                        Debug.LogError("AHORA2");
                        currentState = AttackState.PostAttack;
                        anim.SetTrigger("PostAttack");
                    }
                    break;
            }
        }
        else if (currentState == AttackState.PostAttack && IsCurrentAnimFinished(anim))
        {

            StartCoroutine(DelayedEndAttack());
        }
    }

    private bool playerLocked = false;
    public void StoneMakeDamage()
    {   if (!stoneDamage) return;

        stoneDamage=true;
        player.GetComponent<HealthComponent>().GetDamage(piedra_damage);
        Debug.LogError("PiedraHittedPlayer");
       
        playerLocked = true;
        StartCoroutine(ReleaseStunnedPlayerAfterDelay(piedra_StunTime));
    }


    void stopLock()
    {
        player.GetComponent<PlayerMoveController>().isLockingInput = false;
        playerScript._canDash = true;
        playerScript._canMeleeAttack = true;
        playerScript._canMove = true;
    }
  
    // --- Papel ---
    void PaperAttackLogic()
    {
        if (currentState == AttackState.PreAttack && IsCurrentAnimFinished(anim))
        {
            currentState = AttackState.Attacking;
            anim.SetTrigger("Attack");
            paperVelocity = Vector3.down * piedra_fallSpeed;
        }
        else if (currentState == AttackState.Attacking)
        {
            paperElapsed += Time.deltaTime;
            MoveBoss(paperVelocity);

            if (paperElapsed >= piedra_fallDuration-1.35f) 
            {
                FirePaperProjectiles();
                paperShot = true;
            }
           
            if (paperElapsed >= piedra_fallDuration)
            {
                currentState = AttackState.PostAttack;
                anim.SetTrigger("PostAttack");
            }
        }
        else if (currentState == AttackState.PostAttack && IsCurrentAnimFinished(anim))
        {
            
            StartCoroutine(DelayedEndAttack());

        }
    }

    void FirePaperProjectiles()
    {
        if (paperShot) return;
        foreach (Transform shootPoint in shootpoints_paper)
        {
            GameObject p = Instantiate(paperProjectilePrefab, shootPoint.position, shootPoint.rotation);
            if (p.TryGetComponent(out onCollisionDestroy x))
            {
                x.SetDamage(papel_bulletDamage);
                if (finalROM) x.maxBounces = 2; 
            }
                
            if (p.TryGetComponent(out Rigidbody rb))
                rb.linearVelocity = shootPoint.forward * papel_projectileSpeed;
        }
    }

    // --- Tijeras ---
    int originalPlayerLayer;
    
    bool sisorHittedPlayer = false;
    bool waitingUnstun = false;
    Vector3 stunPosition;
    bool wallDetectedWhilePushing = false;
    Vector3 wallHitPosition;
    bool waitingToUnstun = false;
    Vector3 scissorsRetreatTarget;
    bool retreatingAfterHit = false;
    IEnumerator UnstunAfterDelay()
    {
        yield return new WaitForSeconds(tijera_StunTime);
        playerScript._canDash = true;
        playerScript._canMeleeAttack = true;
        playerScript._canMove = true;
        waitingToUnstun = false;
    }
    
    private void Awake()
    {
        roomBounds = GameObject.Find("BossRoomBounds").GetComponent<BoxCollider>();
    }

    float playerDashRayLength;
    float hittedPlayerDashRayLenght = 2.3f;
    void ScissorsAttackLogic()
    {
        if (currentState == AttackState.PreAttack && IsCurrentAnimFinished(anim))
        {
            currentState = AttackState.Attacking;
            anim.SetTrigger("Attack");
            sisorDirection = (player.position - transform.position).normalized;
            sisorDirection.y = 0f;
            //dashRayLength = playerDashRayLength;
            sisorsDamage = true;
        }
        else if (currentState == AttackState.Attacking)
        {
            sisorElapsed += Time.deltaTime;
            MoveBoss(sisorDirection * tijera_dashSpeed);
            _scissorsDashVFX.Play();
            _scissorsTrail.enabled = true;

            bool wallDetected = false;
            bool playerHit = false;
            int rayCount = 5;
            float totalAngle = 35;
            float angleStep = totalAngle / (rayCount - 1);

            for (int i = 0; i < rayCount; i++)
            {
                float angle = -totalAngle / 2f + angleStep * i;
                Vector3 rayDir = Quaternion.Euler(0, angle, 0) * sisorDirection;
                Ray ray = new Ray(transform.position, rayDir);

                if (Physics.Raycast(ray, out RaycastHit hit, dashRayLength, dashCollisionLayers, QueryTriggerInteraction.Collide))
                {
                    Debug.DrawRay(transform.position, rayDir * dashRayLength, Color.red, 0.1f);     

                    if (hit.collider.gameObject.layer == player.gameObject.layer)
                    {
                        playerHit = true;
                    }
                    else
                    {
                        wallDetected = true;
                    }
                }
            }

            if (wallDetected)
            {
                currentState = AttackState.PostAttack;
                Invoke(nameof(UnEnableScissorsTrail), 0.8f);
                Invoke(nameof(UnEnableScissorsDashVFX), 0.8f);

                anim.SetTrigger("PostAttack");

                if (sisorHittedPlayer)
                {
                    CharacterController cc = player.GetComponent<CharacterController>();
                    if (cc != null) cc.enabled = false;
                    
                    scissorsRetreatTarget = _rb.position - sisorDirection * 3.35f;
                    retreatingAfterHit = true;
                    SisorsMakeDamage();
                    StartCoroutine(ReleaseStunnedPlayerAfterDelay(tijera_StunTime));
                }
            }
            else if (playerHit && !sisorHittedPlayer)
            {
                playerLocked = true;
                sisorHittedPlayer = true;
            }

            if (sisorHittedPlayer)
            {
                Vector3 offset = sisorDirection * 1.5f;
                Vector3 followPos = transform.position + offset;
                followPos.y = player.position.y;
                player.position = followPos;
            }

            if (sisorElapsed >= tijera_dashDuration)
            {
                currentState = AttackState.PostAttack;
                anim.SetTrigger("PostAttack");
            }
        }
        else if (currentState == AttackState.PostAttack && IsCurrentAnimFinished(anim))
        {
            if (!sisorHittedPlayer)
            {
                StartCoroutine(DelayedEndAttack());
            }
        }
    }

    public void UnEnableScissorsTrail()
    {
        _scissorsTrail.enabled = false;
    }   

    public void UnEnableScissorsDashVFX()
    {
        _scissorsDashVFX.Stop();
    }
    public void SisorsMakeDamage()
    {

        if (!sisorsDamage) return;

        sisorsDamage = false;
        player.GetComponent<HealthComponent>().GetDamage(tijera_damage);
        Debug.LogError("TijeraHittedPlayer");
    }
    IEnumerator ReleaseStunnedPlayerAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        playerLocked= false;
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = true;
        player.GetComponent<PlayerMoveController>().isLockingInput = false;
        playerScript._canDash = true;
        playerScript._canMeleeAttack = true;
        playerScript._canMove = true;

        sisorHittedPlayer = false;

        StartCoroutine(DelayedEndAttack());
    }

    IEnumerator DelayedEndAttack()
    {
        stopLock();
        yield return new WaitForSeconds(0.1f); 
        EndAttack();
    }
    void MoveBoss(Vector3 velocity, float customPadding = 2f)
    {
        Vector3 next = _rb.position + velocity * Time.deltaTime;
        Bounds bounds = roomBounds.bounds;

        Vector3 clamped = new Vector3(
            Mathf.Clamp(next.x, bounds.min.x + customPadding, bounds.max.x - customPadding),
            Mathf.Clamp(next.y, bounds.min.y, bounds.max.y),
            Mathf.Clamp(next.z, bounds.min.z + customPadding, bounds.max.z - customPadding)
        );

        _rb.MovePosition(clamped);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            Gizmos.color = Color.red;
            Vector3 origin = transform.position;
            Gizmos.DrawRay(origin, sisorDirection * dashRayLength);
        }
    }
#endif
}
