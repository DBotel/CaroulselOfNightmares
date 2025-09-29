using UnityEngine;

namespace RL.PlayerController
{
    public class PlayerViewMeshRotation : MonoBehaviour
    {
        [SerializeField] private PlayerDependencies _dependencies;
        [SerializeField] private Transform _playerMeshY;

        private float _currentRotationSpeed = 0f;
        private Vector3 _smoothedNormal = Vector3.up;
        private bool wasNearEdge = false;

        public void RotateMesh(Vector3 direction)
        {
            if (direction == Vector3.zero)
            {
                _currentRotationSpeed = 0;
                return;
            }

            if (false)
            {
                // Obtener si el personaje se mueve en la misma dirección en la que dispara
                int animationDirection = GetAnimationDirection(direction);

                // Si el personaje se mueve hacia atrás, ajustar la rotación para que no mire en dirección opuesta al disparo
                if (animationDirection == -1)
                {
                    direction = direction * -1;
                }
            }

            ApplyRotation(direction);
        }

        public void RotateWhenAiming(Vector3 direction)
        {
            if (direction == Vector3.zero) return;
            ApplyRotation(direction);
        }

        public void SetRotationInstantly(Vector3 direction)
        {
            if (direction == Vector3.zero) return;
            direction.Normalize();
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            _playerMeshY.localRotation = Quaternion.Euler(0f, targetAngle, 0f);
        }

        private void ApplyRotation(Vector3 direction)
        {
            direction.Normalize();

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);

            if (Quaternion.Angle(_playerMeshY.localRotation, targetRotation) < _dependencies.playerData.rotationThreshold)
            {
                _currentRotationSpeed = 0f;
                _playerMeshY.localRotation = targetRotation;
                return;
            }

            float currentAngle = _playerMeshY.localRotation.eulerAngles.y;
            float delta = Mathf.DeltaAngle(currentAngle, targetAngle);

            if (Mathf.Abs(delta) >= 175f)
            {
                targetAngle = currentAngle - (360f - Mathf.Abs(delta));
                targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            }

            _currentRotationSpeed = Mathf.MoveTowards(_currentRotationSpeed, _dependencies.playerData.maxRotationSpeed,
                                                        _dependencies.playerData.rotationAcceleration * Time.deltaTime);

            _playerMeshY.localRotation = Quaternion.Slerp(_playerMeshY.localRotation, targetRotation, _currentRotationSpeed * Time.deltaTime);
        }

        public int GetAnimationDirection(Vector3 movementDirection)
        {
            if (movementDirection == Vector3.zero)
                return 1; // O bien 0, según lo que necesites para "sin movimiento"

            // Dirección del apuntado
            Vector3 aimDirection = _dependencies.playerAimController.currentShootPoint.forward;
            aimDirection.y = 0;
            aimDirection.Normalize();

            // Normalizamos la dirección del movimiento
            movementDirection.y = 0;
            movementDirection.Normalize();

            float dot = Vector3.Dot(movementDirection, aimDirection);

            // Umbral para decidir la dirección
            float threshold = 0.1f; // Puedes ajustar este valor

            if (dot < -threshold)
                return -1; // Backward
            else
                return 1;  // Forward
        }


    }
}
