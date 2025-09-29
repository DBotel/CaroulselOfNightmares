using UnityEngine;
using RL.PlayerController;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class CoinTorque : MonoBehaviour
{
    [SerializeField] private float _torqueForce = 3f;
    [SerializeField] private Vector3 _torqueDirection = new Vector3(0, 0, 0);
    [SerializeField] private float _upImpulse = 3f;
    
    private float timer = 0;
    private bool _goToPlayer = false;
    public GameObject _player;
    private Rigidbody _rb;
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.AddForce(_upImpulse * new Vector3(Random.Range(0,1), 1, Random.Range(0,1)), ForceMode.Impulse);
        _rb.AddTorque(_torqueForce * _torqueDirection, ForceMode.Impulse);
        _goToPlayer = false;
        _player = PC_InputsController.Instance.gameObject;
    }

    void Update()
    {
        GoToPlayer();
    }

    void GoToPlayer()
    {
        timer += Time.deltaTime;
        if(_player != null)
        {
            Vector3.Lerp(transform.position, _player.transform.position, timer);
        }
        else
        {
            Debug.LogError("Player no detectado");
        }
    }

    void SetGoToPlayer()
    {
        _goToPlayer = true;
    }
}
