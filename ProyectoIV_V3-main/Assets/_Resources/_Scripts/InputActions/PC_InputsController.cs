
/*

# ╔════════════════════╗ #
# ║        Notas       ║ #
# ╚════════════════════╝ #

El script tiene como funcion almacenar toda la logica de inputs y exportarla a valores.
Tiene que poder se runa clase que llames desde otro script para acceder a la informacion de Inputs.


    - Solo he implementado lo necesario para el movimiento.
*/

using UnityEngine;
using RL.GameInputs;
using UnityEngine.InputSystem;
using System.Runtime.CompilerServices;
using static RL.PlayerController.PlayerState;

namespace RL.PlayerController
{
    //[AddComponentMenu("_HASPlayerController/PC_InputsController")]
    [DefaultExecutionOrder(-2)]
    public class PC_InputsController : MonoBehaviour, InputSystem_Actions.IPlayerActions
    {
        public static PC_InputsController Instance;

        public InputSystem_Actions InputsController { get; private set; } // Referencia a Inputs
        public Vector2 MovementInput { get; private set; }
        public bool isDashing { get; set; }

        public bool isAutoAim { get; private set; }
        public bool isRangeAttack { get; private set; }
        public bool isMeleeAttack { get; set; }


        public enum BufferActions { 
            NULL = 0,
            MELEE = 4,
            RANGE = 5,
            DASH = 3}
        public BufferActions Buffer = BufferActions.NULL;
        private float bufferTime = 0.3f;
        private float bufferTimer;

        private void OnEnable()
        {
            InputsController = new InputSystem_Actions();
            InputsController.Enable();

            InputsController.Player.Enable();
            InputsController.Player.SetCallbacks(this);

            if (Instance != null) Debug.LogError("Hay mas de un PC_InputsController");
            Instance = this;
        }

        private void OnDisable()
        {
            InputsController.Player.Disable();
            InputsController.Player.RemoveCallbacks(this);

            if (Instance == this) Instance = null;
        }

        public void ResetingInputs(PlayerMovementState state)
        {            
            if(isMeleeAttack && (state != PlayerMovementState.AttackingMeele && PlayerDependencies.Instance.playerController._lastState != PlayerMovementState.AttackingMeele)) SetBufferAction(BufferActions.MELEE);
            else if (isRangeAttack && state == PlayerMovementState.AttackingRange) SetBufferAction(BufferActions.RANGE);
            else if (isDashing && state == PlayerMovementState.AttackingMeele) SetBufferAction(BufferActions.DASH);

            isMeleeAttack = false;
            isDashing = false;
        }
        public void HandleBufferTimer()
        {
            if (Buffer != BufferActions.NULL)
            {
                bufferTimer -= Time.deltaTime;
                if (bufferTimer <= 0)
                {
                    Buffer = BufferActions.NULL;
                }
            }
        }
        private void SetBufferAction(BufferActions action)
        {
            Buffer = action;
            bufferTimer = bufferTime;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MovementInput = context.ReadValue<Vector2>();
        }

        public void OnCrouch(InputAction.CallbackContext context)
        {
            //throw new System.NotImplementedException();
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            //throw new System.NotImplementedException();
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                isDashing = true;
            } 
            else if (context.canceled)
            {
                isDashing = false;
            }
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            //throw new System.NotImplementedException();
        }

        public void OnNext(InputAction.CallbackContext context)
        {
            //throw new System.NotImplementedException();
        }

        public void OnPrevious(InputAction.CallbackContext context)
        {
            // throw new System.NotImplementedException();
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            //throw new System.NotImplementedException();
        }

        public void OnAim(InputAction.CallbackContext context)
        {

        }

        public void OnAttackRange(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                isRangeAttack = true;
            }
            else if (context.canceled)
            {
                isRangeAttack = false;
            }
        }

        public void OnAttackMele(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (PlayerDependencies.Instance.playerState.CurrentPlayerMovementState == PlayerMovementState.AttackingMeele
                    && PlayerDependencies.Instance.playerMeeleController.CanAttackAgain()
                    && !PlayerDependencies.Instance.playerMeeleController.AttackAgain
                    && PlayerDependencies.Instance.playerMeeleController.AttackRoutine != null)
                {
                    Debug.Log("Se registró AttackAgain");
                    PlayerDependencies.Instance.playerMeeleController.AttackAgain = true;
                }
                else
                {
                    isMeleeAttack = true;
                }
            }
            else if (context.canceled)
            {
                isMeleeAttack = false;
            }
        }

        public void OnAimAuto(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                isAutoAim = !isAutoAim;
            }
        }
    }
}
