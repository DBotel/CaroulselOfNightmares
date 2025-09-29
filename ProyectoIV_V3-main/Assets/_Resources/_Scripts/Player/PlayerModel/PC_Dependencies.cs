using UnityEngine;

namespace RL.PlayerController
{
    public class PlayerDependencies : MonoBehaviour
    {
        public static PlayerDependencies Instance;

        [Header("Model")]
        public SOPlayerData playerData;
        public SOPlayerTotalStats playerTotalStats;
        public SOPlayerProjectile playerProjectile;
        [Header("View")]
        public PlayerViewMeshRotation rotationPlayerMesh;
        public Animator animator;
        [Header("Controller")]
        public PC_Controller playerController;

        public CharacterController characterController;
        public PlayerMoveController playerMoveController;
        public PlayerState playerState;
        public PlayerHealthComponent playerHealthComponent;
        public PlayerAimController playerAimController;
        public PlayerShootController playerShootController;
        public PC_MeeleController playerMeeleController;
        public PC_Habilidades playerHabilidades;


        private void OnEnable()
        {
            playerTotalStats.Dependencies = this;
        }

        private void OnDisable()
        {
            playerTotalStats.Dependencies = null;
        }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            playerHealthComponent.InitializeHealth();
        }
    }
}
