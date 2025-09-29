using UnityEngine;
using System.Collections;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine.VFX;

public class Enemy_Morter_Bullet : MonoBehaviour
{
    public Enemy_Morter _morter;
    private Transform player;
    private EnemyBaseSO data;
    private Rigidbody rb;

    private enum BulletState { Ascending, Tracking, Falling }
    private BulletState state;

    public Transform shadow;
    public Animator ShadowAnim;

    [SerializeField] Collider coll1;
    [SerializeField] Collider coll2;

    [Header("VFX")]
    [SerializeField] private VisualEffect _landVFX;
    [SerializeField] private VisualEffect _debrisVFX;
    [SerializeField] private VisualEffect _fallVFX;
    public void Setup(Transform playerTarget, EnemyBaseSO dataConfig)
    {
        _landVFX.Stop();
        _debrisVFX.Stop();
        _fallVFX.Stop();
        player = playerTarget;
        shadow.gameObject.SetActive(false);
        if (playerTarget == null) Debug.LogError("No hay playerTarget for morterBullet");
        data = dataConfig;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        state = BulletState.Ascending;
        rb.linearVelocity = Vector3.up * data.morter_bulletShotVelocity;
        StartCoroutine(BulletBehavior());
    }

    bool doonce = false;
    private IEnumerator BulletBehavior()
    {

        yield return new WaitForSeconds(data.morter_bulletTimePreLand);

        state = BulletState.Tracking;
        rb.linearVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezePositionY;
        shadow.gameObject.SetActive(true);
        yield return new WaitForSeconds(data.morter_bulletTimeToLand);

        rb.constraints = RigidbodyConstraints.None;
        state = BulletState.Falling;
        _fallVFX.Play();

        rb.linearVelocity = Vector3.down * data.morter_bulletLandVelocity;
        if (!doonce)
        {
            doonce = true;
            ShadowAnim.SetTrigger("Land");
        }
    }

    private void Update()
    {
        if (_morter.hasDied) Destroy(gameObject);
        if (state == BulletState.Tracking && player != null)
        {
            Vector3 targetPos = new Vector3(player.position.x, transform.position.y, player.position.z);
            Vector3 direction = (targetPos - transform.position).normalized;

            Vector3 horizontalVelocity = new Vector3(direction.x, 0f, direction.z) * data.morter_bulletVelocity;
            rb.linearVelocity = new Vector3(horizontalVelocity.x, rb.linearVelocity.y, horizontalVelocity.z);
        }

        if (transform.position.y < -1f) Destroy(gameObject); // NO me funcionan las colisiones con el suelo de esta escena , imagino que en la final si que ir�
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            HealthComponent health = collision.gameObject.GetComponent<HealthComponent>();
            if (health != null)
            {
                Debug.LogError("MorterBulletHit " + data.morter_bulletDamage);
                health.GetDamage(data.morter_bulletDamage);
            }
            _landVFX.Play();
            _debrisVFX.Play();
            CameraShake.ShakeLow();
            coll1.enabled = false;
            coll2.enabled = false;
            GetComponent<MeshRenderer>().enabled = false;
            Invoke("DestroyMe", 1f);
        }
        else
        {
            coll1.enabled = false;
            coll2.enabled = false;
            _landVFX.Play();
            _debrisVFX.Play();
            CameraShake.ShakeLow();
            Invoke("DestroyMe", 1f);

        }
    }

    void DestroyMe()
    {
        Destroy(gameObject);
    }
}