using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    private float verticalMov;
    private float horizontalMov;
    private float speedf;
    private bool inventoryOpen = false;
    private float fadeTime = 3;
    private float fadeDelay = 3;
    private float gravity = 10;
    private bool placementMode = false;

    private bool jumpReady = true;
    public float jumpCooldown;
    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    [Header("Scrips"), SerializeField]
    PlayerStats playerStats;
    [Header("Game Objects"),SerializeField]
    Rigidbody rigidBody;
    public UIManager uiManager;
    [Header("Values")]
    public float jumpHeight;
    public bool onGround = false;
    public float baseSpeed;
    public float airForce;
    public float acceleration;
    [Header("Ground Check")]
    public float groundDrag;
    public float playerHeight;
    public LayerMask groundLayerMask;
    void Start()
    {
        notRunning();//kad speedf declarintusi ant game start
    }
    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        rigidBody = GetComponent<Rigidbody>();
    }
    void Update()
    {
        //Debug.Log(rigidBody.velocity.magnitude);


        //ground handling
        onGround = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, groundLayerMask);
        if (onGround)
        {
            rigidBody.drag = groundDrag;
        }
        else
        {
            rigidBody.drag = 1;
        }

        if (Input.GetKey(jumpKey) && onGround == true && jumpReady)
        {
            //Debug.Log("jumped");
            jumpReady = false;
            Jump();
            Invoke(nameof(resetJump), jumpCooldown);
        }
        if (Input.GetKeyDown(KeyCode.BackQuote)){
            uiManager.toggleDebugConsole();
        }
        if (Input.GetKeyDown(KeyCode.Tab) && (placementMode == false))
        {
            InventoryOpen();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            craftingOpen();
        }
        //playerStats.stamina and health

        
        if (Input.GetKey(KeyCode.LeftShift) && playerStats.stamina > 0)
        {
            running();
        }
        else if(playerStats.stamina < 100)
        {
            notRunning();
        }
        speedLimit();
        if(DebugConsole.instance != null)
        {
            DebugConsole.instance.horizontalVelocity = rigidBody.velocity.magnitude;
            DebugConsole.instance.verticalVelocity = gravity;
        }
    }
    private void FixedUpdate()
    {
        movement();
        //Add raycast to see if there are steps
    }

    private void Jump()
    {
        rigidBody.velocity = new Vector3(rigidBody.velocity.x, 0, rigidBody.velocity.z);
        rigidBody.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
        playerStats.stamina -= 10;
        fadeTime = 0;
    }
    private void resetJump()
    {
        jumpReady = true;
    }
    //fix ui openings
    public void InventoryOpen()
    {
        inventoryOpen = !inventoryOpen;
        //Cursor.visible = !Cursor.visible;
        uiManager.inventoryPanel(inventoryOpen);
        uiManager.characterPanel(inventoryOpen);
        uiManager.storagePanel(false);
        uiManager.contextPanel(false);
        uiManager.craftingPanel(false);
        if (inventoryOpen == true)
        {
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
    public void openContainer()
    {
        inventoryOpen = false;
        if (uiManager.storage.activeSelf)
        {
            Cursor.lockState = CursorLockMode.Locked;
            uiManager.allUiOff();
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            uiManager.allUiOff();
            uiManager.storagePanel(true);
            uiManager.inventoryPanel(true);

        }
    }
    public void craftingOpen()
    {
        inventoryOpen = false;
        if (uiManager.crafting.activeSelf)
        {
            Cursor.lockState = CursorLockMode.Locked;
            uiManager.allUiOff();
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            uiManager.allUiOff();
            uiManager.craftingPanel(true);
            uiManager.inventoryPanel(true);
        }
    }
    private void speedLimit()
    {
        Vector3 flatSpeed = new Vector3(rigidBody.velocity.x, 0, rigidBody.velocity.z);
        if(flatSpeed.magnitude > speedf)
        {
            Vector3 limitedSpeed = flatSpeed.normalized * speedf;
            rigidBody.velocity = new Vector3(limitedSpeed.x, rigidBody.velocity.y, limitedSpeed.z);
        }
    }
    private void movement()
    {
        verticalMov = Input.GetAxisRaw("Vertical");
        horizontalMov = Input.GetAxisRaw("Horizontal");

        if (onGround)
        {
            rigidBody.AddRelativeForce(new Vector3(horizontalMov, 0, verticalMov).normalized * speedf * acceleration, ForceMode.Force);
            gravity = 10;
        }
        else if (!onGround)
        {
            rigidBody.AddRelativeForce(new Vector3(horizontalMov, 0, verticalMov).normalized * speedf * acceleration * airForce, ForceMode.Force);
            rigidBody.AddRelativeForce(Vector3.down.normalized * gravity);
            gravity += Time.deltaTime * 10;

        }
    }

    private void running()
    {
        playerStats.stamina = playerStats.stamina - Time.deltaTime * 10;
        speedf = baseSpeed * 2.5f;
        fadeTime = 0;
    }
    private void notRunning()
    {
        if (fadeTime >= fadeDelay)
        {
            playerStats.stamina += Time.deltaTime * 5;
        }

        speedf = baseSpeed;
        fadeTime += Time.deltaTime;
    }
    public void placementLock()
    {
        placementMode = true;
        InventoryOpen();
    }
    public void placementUnlock()
    {
        placementMode = false;
    }
}


