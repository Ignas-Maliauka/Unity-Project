using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    public void exitGame()
    {
        Debug.Log("Quiting");
        Application.Quit();
    }
    public void startGame()
    {
        SceneManager.LoadScene("Main Game");
    }
}
