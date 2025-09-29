    using System.Collections;
    using UnityEngine;

    public class onCollisionDestroy : MonoBehaviour
    {
        bool makeDamage = false;
        float damage;
        public float maxTimeLife = 3.5f;
        public bool dntDestroyOnCollision = false;
        public int maxBounces = 0;
        int currentBounces = 0;

        private void Start()
        {
            StartCoroutine(destroy());
        }

        IEnumerator destroy()
        {
            yield return new WaitForSeconds(maxTimeLife);
            Destroy(gameObject);
        }

        public void SetDamage(float d)
        {
            damage = d;
        }

    private void OnTriggerEnter(Collider other)
    {
        HealthComponent xd = other.gameObject.GetComponent<HealthComponent>();
        if (xd != null)
        {
            MakeDamage(xd);
        }
    }

    public void MakeDamage(HealthComponent target)
        {
            if(makeDamage) return;  
            if (target != null)
            {
                makeDamage = true;
                target.GetDamage(damage);
                Debug.LogError("BulletHit " + damage);
                Destroy(gameObject);
            }
        }
        
         
        
    private void OnCollisionEnter(Collision collision)
        {
            if (!makeDamage)
            {
                HealthComponent xd = collision.gameObject.GetComponent<HealthComponent>();
                if (xd != null)
                {
                    MakeDamage(xd);
                }
            }
            
            if (currentBounces < maxBounces)
            {
                currentBounces++;

                if (TryGetComponent(out Rigidbody rb))
                {
                    Vector3 incoming = rb.linearVelocity;
                    Vector3 normal = collision.contacts[0].normal;
                    Vector3 reflectDir = Vector3.Reflect(incoming.normalized, normal);
                    rb.linearVelocity = reflectDir * incoming.magnitude * 0.9f;
                }

            return;
            }
            else
            {
                Destroy(gameObject);
            }

            if (!dntDestroyOnCollision) Destroy(gameObject);
        }
    }