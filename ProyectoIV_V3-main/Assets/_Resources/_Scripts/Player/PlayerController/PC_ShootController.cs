using UnityEngine;
using System.Collections.Generic;

namespace RL.PlayerController
{
    public class PlayerShootController : MonoBehaviour
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] public Transform shootPoint;
        [SerializeField] private PlayerDependencies dependencies;
        [SerializeField] private int initialPoolSize = 20;
        [SerializeField] private int poolExpansionSize = 5; // Cantidad de balas que se agregan cuando el pool se queda vacío.
        [SerializeField] private Transform bulletsParent;

        [SerializeField] private string attackAnimationName = "Shoot"; // Nombre de la animación de disparo en el Animator
        [SerializeField] private float attackTriggerTime = 0.3f; // Momento exacto de disparo en la animación

        private float fireTimer = 0f;
        private List<GameObject> projectilePool;
        public bool isShooting;
        private bool attackTriggered = false;
        private float shootTimer;
        [SerializeField] private float shootDuration = 1f; // Duración de la animación de disparo

        void Start()
        {
            fireTimer = 999f;
            projectilePool = new List<GameObject>();
            ExpandPool(initialPoolSize);
        }

        void Update()
        {
            fireTimer += Time.deltaTime;

            AnimatorStateInfo stateInfo = dependencies.animator.GetCurrentAnimatorStateInfo(3);
            if (stateInfo.IsName(attackAnimationName))
            {
                float normalizedTime = stateInfo.normalizedTime % 1; // Valor entre 0 y 1 dentro del ciclo de la animación

                if (normalizedTime >= attackTriggerTime && !attackTriggered)
                {
                    attackTriggered = true;
                    Shoot();
                }
            }
            else
            {
                attackTriggered = false;
            }

            if (isShooting)
            {
                if (PC_InputsController.Instance.isRangeAttack)
                {
                    shootTimer = shootDuration;
                    return;
                }

                shootTimer -= Time.deltaTime;
                if (shootTimer <= 0f)
                {
                    isShooting = false;
                }
            }
        }

        public bool CanShoot()
        {
            return fireTimer >= dependencies.playerTotalStats.AttackRangeSpeed();
        }

        public void HandlerShoot()
        {
            if (PC_InputsController.Instance == null || !PC_InputsController.Instance.isRangeAttack)
                return;

            if (!CanShoot())
                return;

            // Iniciar la animación de disparo
            dependencies.playerAimController.SetStaticShootPoint();

            fireTimer = 0f;
            StartShooting();
        }

        private void Shoot()
        {
            if (projectilePrefab == null || shootPoint == null)
            {
                Debug.LogWarning("Falta asignar el prefab del proyectil o el punto de disparo");
                return;
            }

            GameObject projectileInstance = GetPooledProjectile();
            if (projectileInstance != null)
            {
                projectileInstance.transform.position = shootPoint.position;
                projectileInstance.transform.rotation = shootPoint.rotation;
                projectileInstance.GetComponent<PlayerProjectile>().InitializeData(dependencies.playerProjectile);
                projectileInstance.SetActive(true);
            }
        }

        private GameObject GetPooledProjectile()
        {
            foreach (var projectile in projectilePool)
            {
                if (!projectile.activeInHierarchy)
                {
                    return projectile;
                }
            }

            // Si no hay proyectiles disponibles, expandimos el pool
            ExpandPool(poolExpansionSize);
            return projectilePool[projectilePool.Count - poolExpansionSize]; // Retornamos el primer nuevo proyectil agregado
        }

        private void ExpandPool(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                GameObject newProjectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
                newProjectile.SetActive(false);
                newProjectile.transform.parent = bulletsParent;
                projectilePool.Add(newProjectile);
            }
            Debug.Log($"Pool expandido: {amount} nuevas balas añadidas. Tamaño actual del pool: {projectilePool.Count}");
        }

        private void StartShooting()
        {
            isShooting = true;
            shootTimer = shootDuration;
        }

        public bool IsShooting()
        {
            return isShooting;
        }
    }
}
