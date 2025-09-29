using UnityEngine;
using Gaskellgames;
using UnityEngine.Animations.Rigging;
using DG.Tweening;

namespace RL.PlayerController
{
    public class PlayerAimController : MonoBehaviour
    {
        #region Variables

        [SerializeField] private float aimRange = 15f;
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private PlayerDependencies _dependencies;
        [SerializeField] public Transform currentShootPoint;
        [SerializeField] public Transform currentStaticShootPoint;

        [SerializeField] public Rig _LookConstrain;

        [SerializeField, ReadOnly]
         public Transform currentTarget;

        #endregion

        #region UnityFunctions

        public void SetStaticShootPoint()
        {
            currentStaticShootPoint.position = _dependencies.playerShootController.shootPoint.position;
        }

        public void SetLookConstrain(bool value)
        {
            if (value)
            {
                if (DOTween.IsTweening("lookConstrain"))
                {
                    DOTween.Kill("lookConstrain");
                }
                _LookConstrain.weight = 1f;
            }
            else{

                if (_LookConstrain.weight == 0) return;

                if (DOTween.IsTweening("lookConstrain"))
                {
                    DOTween.Kill("lookConstrain"); 
                }

                DOTween.To(() => _LookConstrain.weight,
                x => _LookConstrain.weight = x,
                0f,
                0.1f).SetId("lookConstrain"); // Anima de su valor actual a 0 en 0.5 segundos
            }
        }

        private void Update()
        {
            if (PC_InputsController.Instance.isAutoAim)
            {
                AutoAim();
            }
            else
            {
                ManualAim();
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, aimRange);
        }

        #endregion

        #region Aim Logic

        public void AutoAim()
        {
            Collider[] targets = Physics.OverlapSphere(transform.position, aimRange, targetLayer);

            Transform closestTarget = null;
            float closestDistance = Mathf.Infinity;

            foreach (var target in targets)
            {
                float distance = Vector3.Distance(transform.position, target.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestTarget = target.transform;
                }
            }

            if (closestTarget != null)
            {
                currentTarget = closestTarget;
                Vector3 direction = (currentTarget.position - transform.position).normalized;

                RotateShootPoint(direction);

                //_dependencies.rotationPlayerMesh.RotateWhenAiming(direction);
            }
            else
            {
                currentTarget = null;
            }
        }

        public void ManualAim()
        {
            Plane groundPlane = new Plane(Vector3.up, transform.position);
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (groundPlane.Raycast(ray, out float enter))
            {
                Vector3 mouseWorldPosition = ray.GetPoint(enter);
                Vector3 direction = (mouseWorldPosition - transform.position).normalized;

                RotateShootPoint(direction);

                //_dependencies.rotationPlayerMesh.RotateWhenAiming(direction);
            }
        }

        private void RotateShootPoint(Vector3 direction)
        {

            if (_dependencies.playerState.CurrentPlayerMovementState == PlayerState.PlayerMovementState.AttackingMeele) return;

            direction.Normalize();
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            currentShootPoint.localRotation = Quaternion.Euler(0f, targetAngle, 0f);
        }

        #endregion
    }
}
