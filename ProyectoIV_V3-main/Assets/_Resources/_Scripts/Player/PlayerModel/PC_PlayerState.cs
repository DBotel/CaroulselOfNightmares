using UnityEngine;

namespace RL.PlayerController
{
    public class PlayerState : MonoBehaviour
    {
        [field: SerializeField] public PlayerMovementState CurrentPlayerMovementState { get; private set; } = PlayerMovementState.Idling;

        public void SetPlayerMovementState(PlayerMovementState playerMovementState)
        {
            CurrentPlayerMovementState = playerMovementState;
        }

        public enum PlayerMovementState
        {
            Idling = 0,
            Walking = 1,
            Dashing = 3,
            AttackingMeele = 4,
            AttackingRange = 5,
        }
    }
}
