using RL.Engine.GameManagerDependencies;
using UnityEngine;
namespace RL.Engine
{
    public class GameManager : MonoBehaviour
    {
        public GameState State;


       public static GameManager Instance;

        public _SceneManager SceneManager;



        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this.gameObject);
            }
            else
            {
                Debug.LogError("GameManger was setted before");
            }
        }
    }
}
