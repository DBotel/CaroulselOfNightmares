using UnityEngine;

namespace RL.World.Combat
{
    public class CombatZone : MonoBehaviour
    {
        [SerializeField]
        private WavesEnemy WaveSO;
        [SerializeField]
        private Door[] doors;

        private int ActiveEnemies;

        void OnTriggerEnter(Collider other)
        {
           if (other.tag != "Player") return;

            ActiveCombatZone();
        }

        void ActiveCombatZone()
        {
            if (doors.Length <= 0)
            {
                Debug.LogWarning($"Theres no doors in zone combat data {gameObject.name}");
                return;
            }

            //TODO: Depurar en caso de que haya peaks de rendimiento
            foreach (Door door in doors)
            {
                door.CloseDoor();
            }

            if (WaveSO.waves.Length <= 0)
            {
                Debug.LogError($"Theres no enemies in wave data {gameObject.name}");
                return;
            }

            WaveData data = WaveSO.waves[0];

            foreach (EnemyData enemy in data.Enemy)
            {
                Instantiate(enemy.Prefab, enemy.Position, Quaternion.identity);
            }
        }

        void FinishCombatZone()
        {
            if (doors.Length <= 0)
            {
                Debug.LogWarning($"Theres no doors in zone combat data {gameObject.name}");
                return;
            }

            //TODO: Depurar en caso de que haya peaks de rendimiento
            foreach (Door door in doors)
            {
                door.OpenDoor();
            }
        }

        public void RemoveEnemy()
        {
            ActiveEnemies = Mathf.Clamp(ActiveEnemies - 1, 0, ActiveEnemies);
        }


    }
}
