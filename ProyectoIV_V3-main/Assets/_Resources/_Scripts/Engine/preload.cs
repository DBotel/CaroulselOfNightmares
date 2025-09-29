using UnityEngine;

namespace RL.Engine {
    public class preload : MonoBehaviour
    {
        private void Awake()
        {
            
        }

        private void Start()
        {
            GameManager.Instance.State.SetGameState(GameManagerDependencies.GameState.GameStates.PRELOAD);
        }
    }
}
