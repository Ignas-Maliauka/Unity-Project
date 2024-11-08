using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swing : MonoBehaviour
{
    private GameObject mainCamera;
    public LayerMask layerMasksForHit;
    public int damage;
    public float cooldown;
    // Update is called once per frame
    private Ray ray = new Ray();
    private GameObject player;
    private RaycastHit rayHit;
    private bool attackReady = true;
    private Animator animator;
    private void Start()
    {
        player = GameObject.Find("Player");
        Invoke(nameof(resetCooldown), cooldown);
        animator = GetComponent<Animator>();
        mainCamera = GameObject.Find("Main Camera");
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && attackReady && Cursor.lockState == CursorLockMode.Locked)
        {
            animator.SetTrigger("SwingTrigg");
            ray.origin = mainCamera.transform.position;
            ray.direction = mainCamera.transform.forward;
            if (Physics.Raycast(ray, out rayHit, 2, layerMasksForHit))
            {
                rayHit.transform.GetComponent<DestructableStructure>().takeDamage(damage);
            }
            attackReady = false;
            Invoke(nameof(resetCooldown), cooldown);
        }
    }
    private void resetCooldown()
    {
        attackReady = true;
    }
}
