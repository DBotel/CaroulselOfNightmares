using RL.Engine.GameManagerDependencies;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

namespace RL.Engine
{
    public class _SceneManager : MonoBehaviour
    {
        private Coroutine LoadCorutine;

        [SerializeField] private Animator _myanimator;
        [SerializeField] private List<AnimatorOverrideController> fadeTransition;
        [SerializeField] private float _tiempoMinimo;

        public Action OnLoadFinish;
        public Dictionary<int, string> SceneDictionary;

        public int CurrentScene;

        private void Awake()
        {
            LearnDictionary();
        }

        public void NextScene(int Value, int fadein, int fadeout, float MinimalTime)
        {
            if (GameManager.Instance.State.CurrentGameState == GameState.GameStates.LOADING) return;

            if (LoadCorutine != null)
            {
                StopCoroutine(LoadCorutine);
                LoadCorutine = null;
            }
            LoadCorutine = StartCoroutine(LoadCorutineFunction(Value, fadein, fadeout, MinimalTime));
        }

        public void RestartScene()
        {
            SceneManager.LoadScene(SceneDictionary[CurrentScene]);
        }

        IEnumerator LoadCorutineFunction(int Value, int fadein, int fadeout, float LoadTime)
        {
            GameManager.Instance.State.SetGameState(GameState.GameStates.LOADING);

            // Ejecuta la animacion de la transicion
            _myanimator.runtimeAnimatorController = fadeTransition[fadein];
            _myanimator.SetTrigger("NextIn");

            // Comprueba cuando acaba la animacion
            while (true)
            {
                if (_myanimator.GetCurrentAnimatorStateInfo(0).IsName("1"))
                    break;

                yield return null;
            }

            AsyncOperation loadLevel = null;

            if (SceneDictionary.ContainsKey(Value))
            {
                if (GameManager.Instance != null)
                {
                    
                }
                else
                {
                    Debug.LogWarning("No hay GameManager");
                }

                CurrentScene = Value;
                loadLevel = SceneManager.LoadSceneAsync(SceneDictionary[Value]);
            }
            else
                Debug.LogError("La escena no existe en el diccionario.");

            // Comprueba cuando ha acabado de cargar la pantalla (se puede poner mas tiempo si es necesario)
            float time = 0;
            while (true)
            {
                if (loadLevel.isDone && time >= LoadTime + _tiempoMinimo)
                    break;

                time += Time.deltaTime;
                yield return null;
            }

            

            // Ejecuta la siguiente transicion
            _myanimator.runtimeAnimatorController = fadeTransition[fadeout];
            _myanimator.SetTrigger("NextOut");

            // Comprueba si la transicion se ha acabado
            while (true)
            {
                if (_myanimator.GetCurrentAnimatorStateInfo(0).IsName("0"))
                    break;


                yield return null;
            }

            if (OnLoadFinish != null)
            {
                OnLoadFinish();
            }


        }

        private void NextGameStateByDictionary()
        {
            GameState.GameStates state = GameState.GameStates.NONE;
            if(CurrentScene == 0) // Preload
            {
                Debug.LogError("Try dont load Preload");
                state = GameState.GameStates.PRELOAD;
            }


            GameManager.Instance.State.SetGameState(state);
        }

        private void ChargeScene(int Value)
        {
            if (SceneDictionary.ContainsKey(Value))
                SceneManager.LoadScene(SceneDictionary[Value]);
            else
                Debug.LogError("No existe esta entrada en la escena");
        }

        // Aqui es donde se asigna un numero al nombre de la escena, se debe hacer manualmente.
        // Intentaremos dejar del 1-9 para interfaces del menu.
        // Y del 10 al 80 para cada minijuego, donde 10 sera el primero el 20 el segundo...
        // El selector de niveles seran 100 y se le ira sumando uno por cada escena necesaria.
        private void LearnDictionary()
        {
            SceneDictionary = new Dictionary<int, string>();
            //SceneDictionary.Add(1, "MainMenu"); // MainMenu
        }
    }
}
