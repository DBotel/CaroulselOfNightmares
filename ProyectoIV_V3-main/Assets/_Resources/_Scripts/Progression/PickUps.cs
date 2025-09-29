using RL.PlayerController;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.VFX;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof (Rigidbody))]
public class PickUps : MonoBehaviour
{
    [SerializeField] public int _amount;
    [SerializeField] private PickUpType _pickUpType;
    [SerializeField] private GameObject _coinEffect;
    [SerializeField] private VisualEffect _playerHealFX;
    private Transform _playerPos;
    private Rigidbody _rb;
    private BoxCollider _col;
    private bool _goToPlayer;
    private float _timer;

    public static UnityAction<PickUps> OnHealth;
    void Awake()
    {
        _col = GetComponent<BoxCollider>();
        _rb = GetComponent<Rigidbody>();    
        _timer = 0;
        _playerPos = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        if(_pickUpType == PickUpType.Money) 
        {
            Invoke(nameof(SetGoToPlayerTrue), 3f);
            _col.isTrigger = false;
            _rb.useGravity = true;
        }
        if(_pickUpType == PickUpType.Health)
        {
            _playerHealFX = GameObject.FindGameObjectWithTag("HealFX").GetComponent<VisualEffect>();
        }
    }

    void Update()
    {
        if(_goToPlayer)
        {
            GoToPlayer();
        }
    }

    void Obtain()
    {
        switch (_pickUpType)
        {
            case PickUpType.Health:
                bool CanHeal = PlayerDependencies.Instance.playerHealthComponent.GetMaxHealth() > PlayerDependencies.Instance.playerHealthComponent.GetHealth();
                OnHealth?.Invoke(this);

                if (!CanHeal) break;

                // Carlos: Ya esta funcionando
                PlayerDependencies.Instance.playerHealthComponent.IncreaseHealth(_amount);
                _playerHealFX.Play();
                break;

            case PickUpType.Money:
                Bootstrap.addMoney(_amount);
                Instantiate(_coinEffect, transform.position, Quaternion.identity);
                break;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Obtain();
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.layer == 14)
        {
            transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 0.5f, gameObject.transform.position.z);
            _rb.isKinematic = true;
            _col.isTrigger = true;
        }
    }

    void GoToPlayer()
    {
        _timer += Time.deltaTime;
        transform.position = Vector3.Lerp(transform.position, _playerPos.position, _timer);
    }

    void SetGoToPlayerTrue()
    {
        _goToPlayer = true;
    }
}

enum PickUpType
{
    Health,
    Money
}
