using RL.PlayerController;
using UnityEngine;

public class PC_Controller : MonoBehaviour
{
    public PlayerDependencies _dependencies;

    public bool _isDeath = false;

    public bool _canMove = true;
    public bool _canDash = true;
    public bool _canMeleeAttack = true;

    public bool _PitonisaOn = false;

    public Animator _animator;
    int idlingString = Animator.StringToHash("Idle");
    int walkingString = Animator.StringToHash("Walking");
    int rangeString = Animator.StringToHash("Range");
    int onRangeString = Animator.StringToHash("OnRange");
    int MoveMultiplierString = Animator.StringToHash("MoveMultiplier");
    int RandomSeedString = Animator.StringToHash("RandomSeed");
    int isDashingString = Animator.StringToHash("IsDashing");
    int onDashingString = Animator.StringToHash("OnDashing");
    int onMeeleString = Animator.StringToHash("OnMeele");
    int isMeeleString = Animator.StringToHash("isMeele");
    int MeeleDurationString = Animator.StringToHash("MeeleDuration");

    public PlayerState.PlayerMovementState _lastState;

    private void Start()
    {
        _dependencies.playerHealthComponent.InitializeHealth();
    }

    private void FixedUpdate()
    {
        if (_isDeath) return;
        if (_PitonisaOn) return;
        UpdateMovementState();

        PC_InputsController.Instance.HandleBufferTimer();
        PC_InputsController.Instance.ResetingInputs(_dependencies.playerState.CurrentPlayerMovementState);


        SyncAnimation();
        if (_lastState != _dependencies.playerState.CurrentPlayerMovementState) UpdateAnimation();

        if (stateCanMove()) _dependencies.playerMoveController.HandleLateralMovement();
        if (stateCanDash()) _dependencies.playerMoveController.HandleDash();
        _dependencies.playerMoveController.UpdateLastMovementDirection();
    }

    void LateUpdate()
    {
        if (_PitonisaOn) return;
        Vector3 pos = transform.position;
        pos.y = 0.75f; // O la altura que quieras fijar
        transform.position = pos;
    }

    private void Update()
    {
        if (_isDeath) return;
        if (_PitonisaOn) return;
        if (stateCanMeleeAttack())
        {
            PC_InputsController.Instance.isMeleeAttack = false;
            _dependencies.playerMeeleController.PerformMeleeAttack();
        }
        //if (stateCanRangeAttack()) _dependencies.playerShootController.HandlerShoot();
    }

    private void UpdateMovementState()
    {
        _lastState = _dependencies.playerState.CurrentPlayerMovementState;

        bool isMovementInput = PC_InputsController.Instance.MovementInput != Vector2.zero;
        bool isMovingLaterally = _dependencies.playerMoveController.IsMovingLaterally();


        if (_dependencies.playerState.CurrentPlayerMovementState == PlayerState.PlayerMovementState.Dashing)
        {
            Debug.Log("dashing2");
            if (_dependencies.playerMoveController.DashFinished == false) return;
        }


        if (_dependencies.playerState.CurrentPlayerMovementState == PlayerState.PlayerMovementState.AttackingMeele)
        {
            //Debug.Log("melee attacking");

            if (_dependencies.playerMeeleController.isAttacking)
            {

                if (_dependencies.playerMeeleController.isAttacking) return;
            }
        }

        if (!_dependencies.playerMeeleController.isAttacking && 
            (PC_InputsController.Instance.isMeleeAttack || PC_InputsController.Instance.Buffer == PC_InputsController.BufferActions.MELEE) &&
                !_dependencies.playerMeeleController.InColdown())
        {
            //Debug.Log("AttackTime");
            _dependencies.playerState.SetPlayerMovementState(PlayerState.PlayerMovementState.AttackingMeele);
            return;
        }

        if (_dependencies.playerMoveController._IsDashAvaible &&
            (PC_InputsController.Instance.isDashing || PC_InputsController.Instance.Buffer == PC_InputsController.BufferActions.DASH))
        {
            Debug.Log("dashing");
            _dependencies.playerState.SetPlayerMovementState(PlayerState.PlayerMovementState.Dashing);
            return;
        }

        //if (PC_InputsController.Instance.isRangeAttack
        //    && _dependencies.playerShootController.CanShoot())
        //{
        //    _dependencies.playerState.SetPlayerMovementState(PlayerState.PlayerMovementState.AttackingRange);
        //    return;
        //}

        PlayerState.PlayerMovementState newState = (isMovingLaterally || isMovementInput)
            ? PlayerState.PlayerMovementState.Walking
            : PlayerState.PlayerMovementState.Idling;
        _dependencies.playerState.SetPlayerMovementState(newState);
    }

    private void SyncAnimation()
    {
        float movementSpeed = new Vector3(_dependencies.characterController.velocity.x, 0f, _dependencies.characterController.velocity.z).magnitude;
        _animator.SetFloat(MoveMultiplierString, movementSpeed);
        _animator.SetBool(rangeString, _dependencies.playerShootController.isShooting);
        if(!_dependencies.playerShootController.isShooting) _dependencies.playerAimController.SetLookConstrain(false);
        _animator.SetBool(isDashingString, !_dependencies.playerMoveController.DashFinished);
        _animator.SetBool(isMeeleString, _dependencies.playerMeeleController.isAttacking);
        _animator.SetFloat(MeeleDurationString, 1 / _dependencies.playerMeeleController.DurationAttack);


        _animator.SetBool("AttackAgainCombo", _dependencies.playerMeeleController.AttackAgain);
        _animator.SetInteger("InputBuffer", (int)PC_InputsController.Instance.Buffer);
    }

    private void UpdateAnimation()
    {
        switch (_dependencies.playerState.CurrentPlayerMovementState)
        {
            case PlayerState.PlayerMovementState.Walking:
                _animator.SetFloat(RandomSeedString, Random.Range(0f, 1f));
                _animator.SetTrigger(walkingString);
                break;
            case PlayerState.PlayerMovementState.Idling:
                _animator.SetTrigger(idlingString);
                break;
            case PlayerState.PlayerMovementState.AttackingRange:
                _dependencies.playerAimController.SetLookConstrain(true);
                _animator.SetTrigger(onRangeString);
                break;
            case PlayerState.PlayerMovementState.AttackingMeele:
                _dependencies.playerAimController.SetLookConstrain(false);
                _animator.SetTrigger(onMeeleString);
                break;
            case PlayerState.PlayerMovementState.Dashing:
                _dependencies.playerAimController.SetLookConstrain(false);
                _animator.SetTrigger(onDashingString);
                break;
        }
    }

    private bool stateCanMove()
    {
        return _dependencies.playerState.CurrentPlayerMovementState == PlayerState.PlayerMovementState.Idling || _dependencies.playerState.CurrentPlayerMovementState == PlayerState.PlayerMovementState.Walking
            || _dependencies.playerState.CurrentPlayerMovementState == PlayerState.PlayerMovementState.AttackingRange;
    }

    private bool stateCanDash()
    {
        return _canDash && _dependencies.playerState.CurrentPlayerMovementState == PlayerState.PlayerMovementState.Dashing;
    }

    private bool stateCanMeleeAttack()
    {
        return _canMeleeAttack && _dependencies.playerState.CurrentPlayerMovementState == PlayerState.PlayerMovementState.AttackingMeele;
    }

    private bool stateCanRangeAttack()
    {
        return _dependencies.playerState.CurrentPlayerMovementState == PlayerState.PlayerMovementState.AttackingRange;
    }
}