using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEditor;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("GameObjects")]

    public float mouseSensitivity = 200f;
    float mouseX;
    float mouseY;
    public Transform playerBody;
    float xRotation = 0;
    float yRotation = 0;
    public GameObject inventory;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()//some issues exist, fixedUpdate might fix that, keep an eye for this
    {
        transform.position = new Vector3(playerBody.transform.position.x, playerBody.transform.position.y + 0.5f, playerBody.transform.position.z);
        if(inventory.activeInHierarchy == false)
        {
            
            mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * mouseSensitivity;
            mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * mouseSensitivity;

            yRotation += mouseX;
            
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
            playerBody.rotation = Quaternion.Euler(0, yRotation, 0);
        }
    }
}
