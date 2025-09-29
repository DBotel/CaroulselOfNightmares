using System.Collections.Generic;
using UnityEngine;


namespace RL.PlayerController
{
    public class PC_DamageCollider : MonoBehaviour
    {
        private SOPlayerTotalStats stats;
        private List<Collider> hitedCollisions = new List<Collider>();

        [SerializeField]LayerMask EnemigosLayers;

        public void StartCollider(SOPlayerTotalStats realStats)
        {
            stats = realStats;
            hitedCollisions.Clear();
            
        }

        public void OnTriggerEnter(Collider other)
        {
            if (hitedCollisions.Contains(other)) return;

            int otherLayer = other.gameObject.layer;

            if ((EnemigosLayers.value & (1 << otherLayer)) == 0)
            {
                return;
            }

            hitedCollisions.Add(other);

            HealthComponent healthComponent;
            bool IsHealthComponent = other.gameObject.TryGetComponent<HealthComponent>(out healthComponent);
            if (!IsHealthComponent) return;

            healthComponent.EnemyGetDamage(stats.AttackMeeleDamage(), PlayerDependencies.Instance.transform, true);
            
            hitPositions.Add(other.transform.position);
        }
        
        private List<Vector3> hitPositions = new List<Vector3>();

        private void OnDisable()
        {
            Vector3 averageDirection = Vector3.zero;

            if (hitPositions.Count > 0)
            {
                foreach (Vector3 pos in hitPositions)
                {
                    averageDirection += (pos - PlayerDependencies.Instance.transform.position).normalized;
                    averageDirection /= hitPositions.Count;


                    Debug.Log("DETECTE COLISION");

                    //PlayerDependencies.Instance.playerMeeleController.attackPoint.position = new Vector3(
                    //    averageDirection.x,
                    //    PlayerDependencies.Instance.playerMeeleController.attackPoint.position.y,
                    //    averageDirection.z
                    //    );
                }

            }
            else
            {
                averageDirection += (transform.forward).normalized;
            }


            averageDirection.y = 0f;
            averageDirection.Normalize();

            PlayerDependencies.Instance.playerMoveController.ApplyRecoilAndRotate(averageDirection, 7.15f, 0.07f);


            hitedCollisions.Clear();
        }
    }
}

