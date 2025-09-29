using RL.PlayerController;
using System.Collections;
using UnityEngine;

namespace RL.PlayerController
{
    public class PC_MeeleController : MonoBehaviour
    {
        [SerializeField] private GameObject attackColliderPrefab; // Prefab del collider de ataque
        [SerializeField] public Transform attackPoint; // Punto donde ocurre el ataque
        [SerializeField] private PlayerDependencies dependencies; // Dependencias del jugador

       /* [HideInInspector] */public float DurationAttack;

        private float attackTimer = 0f; // Temporizador para controlar la velocidad de ataque
        public bool isAttacking = false; // Estado de si el jugador está realizando un ataque
        private bool attackTriggered = false;

        [SerializeField] private string attackAnimationName1 = "Attack1"; // Primera animación de ataque
        [SerializeField] private string attackAnimationName2 = "Attack2"; // Segunda animación de ataque
        [SerializeField] private float attackTriggerTime = 0.3f;
        [SerializeField] private float comboResetTime = 0.5f;

        private int comboCounter = 0; // Contador para el combo
        private float comboTimer = 0f; // Temporizador para el combo

        private bool isComboCanceled = false; // Estado que indica si el combo ha sido cancelado

        public Coroutine AttackRoutine;

        public bool AttackAgain = false;

        private void Start()
        {
            DurationAttack = CalculateDuration();
        }

        void Update()
        {
            attackTimer += Time.deltaTime;

            if (isAttacking)
            {
                AnimatorStateInfo stateInfo = dependencies.animator.GetCurrentAnimatorStateInfo(4);

                // Verificamos qué animación está actualmente en ejecución
                if (stateInfo.IsName(attackAnimationName1) || stateInfo.IsName(attackAnimationName2))
                {
                    float normalizedTime = stateInfo.normalizedTime % 1; // Valor entre 0 y 1 dentro del ciclo de la animación

                    if (normalizedTime >= attackTriggerTime && !attackTriggered)
                    {
                        attackTriggered = true;
                        Debug.Log("llegue 1");
                        ExecuteMeleeAttack();
                    }
                }
                else
                {
                    // Si ya no estamos en la animación de ataque, permitimos un nuevo ataque
                    attackTriggered = false;
                }
            }

            // Reseteamos el combo si ha pasado mucho tiempo entre ataques
            if (comboTimer > 0f)
            {
                comboTimer -= Time.deltaTime;
                if (comboTimer <= 0f || isComboCanceled)
                {
                    // Si el combo no fue cancelado, reseteamos el contador
                    comboCounter = 0;
                }
            }
        }

        public bool InColdown()
        {
            return attackTimer < dependencies.playerTotalStats.AttackMeleeSpeed();
        }

        public void PerformMeleeAttack()
        {

            if (isAttacking || InColdown())
                return;

            
            ForcePerformAttack();
        }

        public void ForcePerformAttack()
        {
            comboTimer = comboResetTime; // El tiempo para poder hacer el siguiente golpe en el combo (ajústalo según sea necesario)

            if (comboCounter == 0)
            {
                comboCounter = 1; // Primer golpe en el combo
            }
            else if (comboCounter == 1)
            {
                comboCounter = 0;
            }

            dependencies.animator.SetInteger("comboNumber", comboCounter);

            AttackAgain = false;

            if (attackColliderPrefab == null || attackPoint == null)
            {
                Debug.LogWarning("Falta asignar el prefab del collider de ataque o el punto de ataque.");
                return;
            }

            dependencies.rotationPlayerMesh.SetRotationInstantly(attackPoint.forward);

            // Marca que el jugador está realizando un ataque
            isAttacking = true;
        }

        private void ExecuteMeleeAttack()
        {
            // Crear el collider de ataque
            GameObject attackInstance = Instantiate(attackColliderPrefab, attackPoint.position, attackPoint.rotation);
            attackInstance.transform.parent = attackPoint.transform;
            attackInstance.GetComponent<PC_DamageCollider>().StartCollider(dependencies.playerTotalStats);

            // Calcular la duración del ataque
            DurationAttack = CalculateDuration();

            // Detener el movimiento del personaje durante el ataque
            dependencies.characterController.SimpleMove(Vector3.zero);

            // Destruir el collider después de la duración
            Destroy(attackInstance, DurationAttack);

            // Resetear el ataque después de que termine la animación
            if(AttackRoutine == null) AttackRoutine = StartCoroutine(ResetAttackTimer(DurationAttack));
        }

        // Coroutine para reiniciar el temporizador una vez que el ataque ha finalizado
        private IEnumerator ResetAttackTimer(float duration)
        {
            Debug.Log("Llegue");
            dependencies.animator.SetBool("ResetAttack", true);
            yield return new WaitForSeconds(duration);

            dependencies.animator.SetBool("ResetAttack", false);
            Debug.Log($"El valor de attackagain es {AttackAgain}");
            AttackRoutine = null;
            if (CanAttackAgain() && AttackAgain)
            {
                Debug.Log("a atacar");
                ForcePerformAttack();

                dependencies.animator.ResetTrigger("OnMeele");
                dependencies.animator.SetTrigger("OnMeele");
                //if (AttackRoutine == null)
                //{
                //    AttackRoutine = StartCoroutine(ResetAttackTimer(DurationAttack));
                //}
            }
            else
            {
                AttackAgain = false;
                attackTimer = 0f; // Reiniciar el temporizador
                isAttacking = false; // Terminar el ataque
            }
            AttackAgain = false;
        }

        public bool CanAttackAgain()
        {
            return (attackTimer >= dependencies.playerTotalStats.AttackMeleeSpeed() - 0.05f); // Ajustar para asegurarse de que el tiempo de ataque esté cubierto

        }

        private float CalculateDuration()
        {
            float duration = Mathf.Max(0.9f * dependencies.playerTotalStats.AttackMeleeSpeed(), 0.2f);
            return duration; // Asegúrate de que la duración sea suficiente para que la animación se complete
        }


        // Función para cancelar el combo
        public void CancelCombo()
        {
            isComboCanceled = true;
            comboCounter = 0; // Reiniciar el contador de combo

            // Aquí puedes ejecutar alguna animación o acción al cancelar el combo.
            // Por ejemplo, ejecutar una animación de "fallo de combo" o "frenar el ataque":
            dependencies.animator.Play("CancelAnimation");  // Reemplaza "CancelAnimation" con la animación deseada

            // También puedes hacer que el personaje se detenga o realice alguna otra acción.
            dependencies.characterController.SimpleMove(Vector3.zero);
        }
    }
}
