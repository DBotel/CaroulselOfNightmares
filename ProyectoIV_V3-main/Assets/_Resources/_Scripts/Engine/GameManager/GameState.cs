using UnityEngine;

namespace RL.Engine.GameManagerDependencies
{
    public class GameState : MonoBehaviour
    {
        [field: SerializeField] public GameStates CurrentGameState { get; private set; } = GameStates.NONE;
        [field: SerializeField] public InGameStates CurrentInGameState { get; private set; } = InGameStates.NONE;


        public void SetGameState(GameStates state)
        {
            CurrentGameState = state;
        }

        public void SerInGameState(InGameStates state)
        {
            CurrentInGameState = state;
        }

        public enum GameStates
        {
            NONE = 0,
            PRELOAD = 1,
            LOADING = 2,
            MAIN_MENU = 3,
            IN_GAME = 4,
            PAUSE = 5,
            ENDING = 6,
        }

        public enum InGameStates
        {
            NONE = 0,
            WALKING = 1,
            ANIMATION = 2,
            INTERFACE = 3,
            COMBAT = 4,
            DIALOGUE = 5,
        }
    }
}
