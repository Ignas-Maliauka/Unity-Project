using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    private float verticalMov;
    private float horizontalMov;
    private float speedf;
    private float staminaRegen = 5;
    private float fadeTime = 3;
    private float fadeDelay = 3;
    private float gravity = 10;

    public bool movementLocked = false;

    private bool jumpReady = true;
    public float jumpCooldown;

    private PlayerStats playerStats;
    private Rigidbody rigidBody;

    [Header("Game Objects"),SerializeField]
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

        //ground handling
        onGround = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, groundLayerMask);
        if (onGround)
        {
            rigidBody.linearDamping = groundDrag;
        }
        else
        {
            rigidBody.linearDamping = 1;
        }



        speedLimit();
        if(DebugConsole.instance != null)
        {
            DebugConsole.instance.horizontalVelocity = rigidBody.linearVelocity.magnitude;
            DebugConsole.instance.verticalVelocity = gravity;
        }
    }
    private void FixedUpdate()
    {
        movement();
        //Add raycast to see if there are steps
    }

    public void Jump()
    {
        if (onGround == true && jumpReady)
        {
            jumpReady = false;
            Invoke(nameof(resetJump), jumpCooldown);
            rigidBody.linearVelocity = new Vector3(rigidBody.linearVelocity.x, 0, rigidBody.linearVelocity.z);
            rigidBody.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
            playerStats.stamina -= 10;
            fadeTime = 0;
        }
    }
    private void resetJump()
    {
        jumpReady = true;
    }
    //fix ui openings

    private void speedLimit()
    {
        Vector3 flatSpeed = new Vector3(rigidBody.linearVelocity.x, 0, rigidBody.linearVelocity.z);
        if(flatSpeed.magnitude > speedf)
        {
            Vector3 limitedSpeed = flatSpeed.normalized * speedf;
            rigidBody.linearVelocity = new Vector3(limitedSpeed.x, rigidBody.linearVelocity.y, limitedSpeed.z);
        }
    }
    private void movement()
    {

        verticalMov = Input.GetAxisRaw("Vertical");
        horizontalMov = Input.GetAxisRaw("Horizontal");
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();
        Vector3 moveDir = (camForward * verticalMov + camRight * horizontalMov).normalized;
        Debug.Log(moveDir);

        if (onGround)
        {
            if (!movementLocked) { rigidBody.AddForce(moveDir * speedf * acceleration, ForceMode.Force); }
            
            gravity = 10;
        }
        else if (!onGround)
        {
            if (!movementLocked) { rigidBody.AddForce(moveDir * speedf * acceleration * airForce, ForceMode.Force); }
            rigidBody.AddForce(Vector3.down.normalized * gravity);
            gravity += Time.deltaTime * 10;

        }
    }

    public void running()
    {
        playerStats.stamina = playerStats.stamina - Time.deltaTime * 10;
        speedf = baseSpeed * 2.5f;
        fadeTime = 0;
    }
    public void notRunning()
    {
        if (fadeTime >= fadeDelay)
        {
            playerStats.stamina += Time.deltaTime * staminaRegen;
        }

        speedf = baseSpeed;
        fadeTime += Time.deltaTime;
    }

}


