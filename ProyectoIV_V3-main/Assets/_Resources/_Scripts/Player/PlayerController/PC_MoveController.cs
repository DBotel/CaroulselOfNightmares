using UnityEngine;
using System.Collections;

namespace RL.PlayerController
{
    public class PlayerMoveController : MonoBehaviour
    {
        #region Variables

        [SerializeField] private PlayerDependencies dependencies;

        public bool _IsDashAvaible = true;
        private Vector3 _lastMovementDirection = Vector3.zero;

        public bool DashFinished { get; private set; }

        [Header("Dash Settings")]
        [SerializeField] private float dashForce = 10f;
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private float dashCooldown = 1f;

        [Header("Input Lock Settings")]
        [SerializeField] private float inputLockDuration = 0.5f;
        public bool isLockingInput = false;

        #endregion

        #region UnityFunctions

        private void Awake()
        {
            if (PC_InputsController.Instance == null)
            {
                Debug.LogError("Falta un PC_InputsController");
            }
        }

        #endregion

        #region Movement

        public void HandleLateralMovement()
        {
            if (isLockingInput) return;

            Vector2 input = PC_InputsController.Instance.MovementInput;
            Vector3 movementDirection = new Vector3(input.x, 0f, input.y);

            float acceleration = dependencies.playerData.runAcceleration;
            Vector3 accelerationDelta = movementDirection * acceleration * Time.deltaTime;

            Vector3 currentVelocity = dependencies.characterController.velocity;
            // Extraemos la componente horizontal correctamente (usar .z en vez de .y)
            Vector3 horizontalVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
            horizontalVelocity += accelerationDelta;

            float speedMultiplier = dependencies.playerTotalStats.SpeedModify();
            float maxSpeed = dependencies.playerData.runSpeed * speedMultiplier;

            float baseDrag = dependencies.playerData.drag;
            float effectiveDrag = (speedMultiplier > 1f) ? baseDrag / speedMultiplier : baseDrag;
            float dragFactor = Mathf.Clamp(1f - effectiveDrag * Time.deltaTime, 0f, 1f);
            horizontalVelocity *= dragFactor;

            horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, maxSpeed);

            dependencies.characterController.Move(horizontalVelocity * Time.deltaTime);

            //if (dependencies.playerAimController.currentTarget == null && PC_InputsController.Instance.isAutoAim)
            //{
            //    dependencies.rotationPlayerMesh.RotateMesh(movementDirection);
            //}
            dependencies.rotationPlayerMesh.RotateMesh(movementDirection);
        }

        public void UpdateLastMovementDirection()
        {
            Vector2 input = PC_InputsController.Instance.MovementInput;
            if (input != Vector2.zero)
            {
                _lastMovementDirection = new Vector3(input.x, 0f, input.y).normalized;
            }
        }

        public void HandleDash()
        {
            if (!_IsDashAvaible)
                return;

            _IsDashAvaible = false;
            DashFinished = false;

            Vector2 input = PC_InputsController.Instance.MovementInput;
            Vector3 dashDirection = new Vector3(input.x, 0f, input.y).normalized;

            // Si no hay input, usamos la última dirección o la dirección por defecto (forward)
            if (dashDirection == Vector3.zero)
            {
                dashDirection = _lastMovementDirection != Vector3.zero ? _lastMovementDirection : transform.forward;
            }

            dependencies.rotationPlayerMesh.SetRotationInstantly(dashDirection);
            StartCoroutine(InputLockCoroutine());
            StartCoroutine(DashCoroutine(dashDirection));
        }

        private IEnumerator InputLockCoroutine()
        {
            isLockingInput = true;

            // Tiempo independiente para el bloqueo de input
            yield return new WaitForSeconds(inputLockDuration);
            dependencies.characterController.Move(Vector2.zero);
            isLockingInput = false;
        }

        private IEnumerator DashCoroutine(Vector3 direction)
        {
            float elapsedTime = 0f;

            while (elapsedTime < dashDuration)
            {
                dependencies.characterController.Move(direction * dashForce * Time.deltaTime);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            DashFinished = true;

            yield return new WaitForSeconds(dashCooldown);
            _IsDashAvaible = true;
        }


        #endregion

        #region Checkers

        public bool IsMovingLaterally()
        {
            Vector3 velocity = dependencies.characterController.velocity;
            Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
            return horizontalVelocity.magnitude > 0.1f;
        }

        #endregion

        #region ForwardKnockBack
        public void ApplyRecoilAndRotate(Vector3 direction, float force, float duration)
        {
            if (!dependencies.playerMeeleController.AttackAgain) return;
            direction.y = 0f;
            direction.Normalize();
            dependencies.rotationPlayerMesh.SetRotationInstantly(direction);
            ApplyRecoil(direction, force, duration);
        }
        public void ApplyRecoil(Vector3 direction, float force, float duration)
        {
            StartCoroutine(ApplyRecoilCoroutine(direction, force, duration));
        }

        private IEnumerator ApplyRecoilCoroutine(Vector3 direction, float force, float duration)
        {
            float timer = 0f;
            while (timer < duration)
            {
                dependencies.characterController.Move(direction * force * Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        #endregion
    }
}
