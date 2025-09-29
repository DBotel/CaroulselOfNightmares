using System.Collections;
using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] private Animator _transitionAnimator;
    [SerializeField] private float _transitionTime = 1f;

    public void LoadNextLevel(string sceneName)
    {
        // Start the coroutine to load the level
        StartCoroutine(LoadLevel(sceneName));
    }

    public void LoadDungeon()
    {
        /*if(NightsController.s_currentNight == 0)
        {
            LoadNextLevel("DungeonGeneratorNight1");
        }
        else if (NightsController.s_currentNight == 1)
        {
            LoadNextLevel("DungeonGeneratorNight2");
        }
        else if (NightsController.s_currentNight == 2)
        {
            LoadNextLevel("DungeonGeneratorNight3");
        }*/
        LoadNextLevel("DungeonGenerator");
        
    }


    IEnumerator LoadLevel(string sceneName)
    {
        // Play the transition animation
        _transitionAnimator.SetBool("Start", true);

        // Wait for the animation to finish
        yield return new WaitForSeconds(_transitionTime);

        // Load the new scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}
