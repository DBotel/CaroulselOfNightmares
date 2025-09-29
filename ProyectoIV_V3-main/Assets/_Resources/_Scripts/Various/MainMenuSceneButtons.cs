using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSceneButtons : MonoBehaviour
{
    [SerializeField] private string _playSceneNight1;
    [SerializeField] private string _playSceneNight2;
    [SerializeField] private string _playSceneNight3;
    [SerializeField] private string _upgradeSceneName;

    public GameObject loadingScreen;

    public void GoToPlayScene()
    {
        Instantiate(loadingScreen, Vector3.zero, Quaternion.identity);
        StartCoroutine(LoadSceneGG());
    }

    IEnumerator LoadSceneGG()
    {
        yield return new WaitForSeconds(4);
        switch (Bootstrap.dungeonLevel)
        {
            case 0:
                SceneManager.LoadScene(_playSceneNight1);
                break;
            case 1:
                SceneManager.LoadScene(_playSceneNight2);
                break;
            case 2:
                SceneManager.LoadScene(_playSceneNight3);
                break;
            default:
                SceneManager.LoadScene(_playSceneNight1);
                break;
        }
    }

    public void GoToUpgradeScene()
    {
        SceneManager.LoadScene(_upgradeSceneName);
    }
    
    public void ExitGame()
    {
        Application.Quit();
    }
}
