using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace RL.PlayerController
{

    public class PlayerHealthComponent : HealthComponent
    {
        //public UI_Transition GameOverUI; //Interfaz que se muestra cuando muere el jugador.
        public PlayerDependencies dependencies; //Dependencias del jugador.
        static public Action<int> OnHealthChanged; //Evento que se activa cuando la vida del jugador cambia.
        
        public UI_Transition GameOverUI; //Interfaz que se muestra cuando muere el jugador.    


        private void Start()
        {
            GameOverUI.gameObject.SetActive(false);
        }

        

        protected override void GetDamageEvent()
        {
            if (GetHealth() <= 0) return;
            base.GetDamageEvent(); //Llamamos al evento de recibir daño que heredamos de HealthComponent.
            OnHealthChanged?.Invoke((int)GetHealth()); //Llamamos al evento de cambiar vida.
            CameraShake.ShakeMid(); //Shake de la cámara.
            DamageInvulnerability(); //Activamos invulnerabilidad.
        }

        protected override void Die()
        {
            OnHealthChanged?.Invoke((int)GetHealth());
            dependencies.playerController._isDeath = true; //Activamos la muerte del jugador.
            StartCoroutine(DieRoutine());
        }

        public IEnumerator DieRoutine()
        {
            dependencies.animator.SetTrigger("Death");
            yield return new WaitForSeconds(1.084f);
            GameOverUI.gameObject.SetActive(true);
            GameOverUI.PlayTransition();
            yield return new WaitForSeconds(2.916f);

        }

        public override void InitializeHealth()
        {
            SetMaxHealth(dependencies.playerTotalStats.healthMax); //Inicializamos la vida a la máxima del jugador.
            base.InitializeHealth(); //Función de iniciallizar vida heredada de HealthComponent.
            OnHealthChanged?.Invoke((int)GetHealth()); //Cambia la vida.
        }

        public override void IncreaseHealth(float newHealth)
        {
            base.IncreaseHealth(newHealth);
            OnHealthChanged?.Invoke((int)GetHealth()); //Cambia la vida.
        }

        public override void SetMaxHealth(float newHealth)
        {
            base.SetMaxHealth(newHealth);
            OnHealthChanged?.Invoke((int)GetHealth());
        }
    }
}
