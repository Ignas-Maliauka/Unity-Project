using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class LoadingScene : MonoBehaviour
{
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private Slider loadingSlider;
    private AsyncOperation loadOperation;

    public void LoadLevelButton(string levelToLoad)
    {
        //run async operation
        //loadOperation = SceneManager.LoadSceneAsync(levelToLoad, LoadSceneMode.Additive);
        //loadOperation.allowSceneActivation = false;
        SceneManager.LoadScene(1);

    }
    private void loadScene()

    {
        loadOperation.allowSceneActivation = true;
        SceneManager.UnloadSceneAsync("Main Menu");
        //SceneManager.SetActiveScene(SceneManager.GetSceneByName("Main Game"));
    }

}
