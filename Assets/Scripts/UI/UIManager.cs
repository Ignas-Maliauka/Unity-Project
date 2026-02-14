using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Image PausePanel;
    public Image GameOverPanel;
    public GameObject player;
    public static bool lockConsole = true;
    [SerializeField] private GameObject console;
    [SerializeField] private GameObject options;
    [SerializeField] private GameObject mainHud;

    [Header("Inventory Panels")]
    public GameObject inventory;
    public GameObject character;
    public GameObject context;
    public GameObject crafting;
    public GameObject storage;
    
    public CinemachineCamera cinemachine;
    //rare calls
    public void gameOverCall()
    {
        GameOverPanel.gameObject.SetActive(true);

        player.SetActive(false);
        Cursor.lockState = CursorLockMode.None;

    }
    public void restartScene()
    {
        SceneManager.LoadScene("Main Game");
    }

    public void switchMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1;
    }
    // ui object definitions
    public void InventoryPanel(bool status)
    {
        inventory.gameObject.SetActive(status);
    }
    public void CharacterPanel(bool status)
    {
        character.gameObject.SetActive(status);
    }
    public void ContextPanel(bool status)
    {
        context.gameObject.SetActive(status);
    }
    public void CraftingPanel(bool status)
    {
        crafting.gameObject.SetActive(status);
    }
    public void StoragePanel(bool status)
    {
        storage.gameObject.SetActive(status);
    }
    public void AllUIOff()
    {
        InventoryPanel(false);
        CharacterPanel(false);
        ContextPanel(false);
        CraftingPanel(false);
        StoragePanel(false);
        CursorLock();
    }
    public void ToggleDebugConsole()
    {
        EventSystem.current.SetSelectedGameObject(null);
        if (console.activeSelf)
        {
            player.GetComponent<PlayerInput>().toggleMovementLock(false);
            console.SetActive(false);
        }
        else
        {
            AllUIOff();
            if (lockConsole)
            {
                player.GetComponent<PlayerInput>().toggleMovementLock(true);
            }
            console.SetActive(true);
        }
    }
    public void DebugConsole(bool status)
    {
        console.gameObject.SetActive(status);
    }
    public void ToggleOptions()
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
    public void Options(bool status)
    {
        options.gameObject.SetActive(status);
    }
    public void ToggleHud()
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
    public void Hud(bool status)
    {
        mainHud.gameObject.SetActive(status);
    }

    // actual ui calls
    //!!!
    public void escapeMenu()
    {
        AllUIOff();
        if (PausePanel.IsActive())
        {
            PausePanel.gameObject.SetActive(false);
            //Time.timeScale = 1;
            CursorLock();
        }
        else
        {
            PausePanel.gameObject.SetActive(true);
            //Time.timeScale = 0;
            CursorUnlock();
        }
    }
    public void InventoryOpen()
    {
        if (inventory.activeSelf)
        {
            AllUIOff();
        }
        else
        {
            InventoryPanel(true);
            CharacterPanel(true);

            StoragePanel(false);
            ContextPanel(false);
            CraftingPanel(false);
            CursorUnlock();
        }
        
    }
    public void openContainer()
    {
        if (storage.activeSelf)
        {
            AllUIOff();
        }
        else
        {
            AllUIOff();
            CursorUnlock();
            StoragePanel(true);
            InventoryPanel(true);

        }
    }
    public void CraftingOpen()
    {
        if (crafting.activeSelf)
        {
            AllUIOff();
        }
        else
        {
            AllUIOff();
            CursorUnlock();
            CraftingPanel(true);
            InventoryPanel(true);
        }
    }
    private void CursorLock()
    {
        Cursor.lockState = CursorLockMode.Locked;
        cinemachine.GetComponent<CinemachineInputAxisController>().enabled = true;

    }
    private void CursorUnlock()
    {
        Cursor.lockState = CursorLockMode.None;
        cinemachine.GetComponent<CinemachineInputAxisController>().enabled = false;
    }
}
