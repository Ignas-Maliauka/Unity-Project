using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Image PausePanel;
    public Image GameOverPanel;
    public GameObject player;

    [SerializeField] private GameObject console;
    [SerializeField] private GameObject options;
    [SerializeField] private GameObject mainHud;

    [Header("Inventory Panels")]
    public GameObject inventory;
    public GameObject character;
    public GameObject context;
    public GameObject crafting;
    public GameObject storage;
    


    public void gameOverCall()
    {
        GameOverPanel.gameObject.SetActive(true);

        gameObject.GetComponent<PlayerController>().enabled = false;
        Cursor.lockState = CursorLockMode.None;

    }
    public void restartScene()
    {
        SceneManager.LoadScene("Main Game");
    }
    private void Update()
    {
        //pause game
        //allows jumping while paused??
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            escapeMenu();
        }
        if (player.GetComponent<PlayerStats>().health <= 0)
        {
            gameOverCall();
        }
    }
    public void switchMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1;
    }

    public void inventoryPanel(bool status)
    {
        inventory.gameObject.SetActive(status);
    }
    public void characterPanel(bool status)
    {
        character.gameObject.SetActive(status);
    }
    public void contextPanel(bool status)
    {
        context.gameObject.SetActive(status);
    }
    public void craftingPanel(bool status)
    {
        crafting.gameObject.SetActive(status);
    }
    public void storagePanel(bool status)
    {
        storage.gameObject.SetActive(status);
    }
    public void allUiOff()
    {
        inventory.gameObject.SetActive(false);
        character.gameObject.SetActive(false);
        context.gameObject.SetActive(false);
        crafting.gameObject.SetActive(false);
        storage.gameObject.SetActive(false);

    }
    public void toggleDebugConsole()
    {
        if (console.activeSelf)
        {
            console.SetActive(false);
        }
        else
        {
            console.SetActive(true);
        }
    }
    public void toggleOptions()
    {
        if (options.activeSelf)
        {
            options.SetActive(false);
        }
        else
        {
            options.SetActive(true);
        }
    }
    public void toggleHud()
    {
        if (mainHud.activeSelf)
        {
            mainHud.SetActive(false);
        }
        else
        {
            mainHud.SetActive(true);
        }
    }
    public void escapeMenu()
    {
        if (PausePanel.IsActive())
        {
            PausePanel.gameObject.SetActive(false);
            //Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            PausePanel.gameObject.SetActive(true);
            //Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
        }
    }

}
