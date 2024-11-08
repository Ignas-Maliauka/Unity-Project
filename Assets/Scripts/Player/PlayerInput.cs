using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [Header("Scrips")]
    private PlayerStats playerStats;
    private PlayerController controller;
    public UIManager uiManager;
    public GameObject cameraObject;
    private UseLine interactible;
    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;

    public bool placementMode = false;
    private void Start()
    {
        controller = GetComponent<PlayerController>();
        playerStats = GetComponent<PlayerStats>();
        interactible = cameraObject.gameObject.GetComponentInChildren<UseLine>();
    }

    public void placementLock()
    {
        placementMode = true;
        //InventoryOpen();
    }
    public void placementUnlock()
    {
        placementMode = false;
    }
    private void Update()
    {
        //pause game
        //allows jumping while paused??
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            uiManager.escapeMenu();
        }
        if (Input.GetKey(jumpKey))
        {
            controller.Jump();
            
        }
        if (Input.GetKeyDown(KeyCode.BackQuote))
        {
            uiManager.ToggleDebugConsole();
        }
        if (Input.GetKeyDown(KeyCode.Tab) && (placementMode == false))
        {
            uiManager.InventoryOpen();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            uiManager.CraftingOpen();
        }
        //playerStats.stamina and health
        if (Input.GetKeyDown(KeyCode.E))
        {
            interactible.Interacted();
        }

        if (Input.GetKey(KeyCode.LeftShift) && playerStats.stamina > 0)
        {
            controller.running();
        }
        else if (playerStats.stamina < 100)
        {
            controller.notRunning();
        }
    }
}
