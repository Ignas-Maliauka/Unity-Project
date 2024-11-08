using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Networking.UnityWebRequest;

public class MenuManager : MonoBehaviour
{
    public GameObject startMenu;
    public GameObject seedField;
    private int mapSeed;
    private bool gameMenu = false;
    public HeightMapSettings heightMapSettings;
    public void exitGame()
    {
        Debug.Log("Quiting");
        Application.Quit();
    }
    public void startGame()
    {
        string number = seedField.gameObject.GetComponent<TMP_InputField>().text;
        if (number == "")
        {
            mapSeed = UnityEngine.Random.Range(0, 10000);
        }
        else
        {
            
            mapSeed = int.Parse(number);
        }
        heightMapSettings.noiseSettings.seed = mapSeed;
        SceneManager.LoadScene("Main Game");

    }
    public void beginGameMenu()
    {
        gameMenu = !gameMenu;
        startMenu.SetActive(gameMenu);
    }
    
}
