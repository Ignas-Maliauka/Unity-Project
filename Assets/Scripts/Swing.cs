using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swing : MonoBehaviour
{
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
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && attackReady && Cursor.lockState == CursorLockMode.Locked)
        {
            animator.SetTrigger("SwingTrigg");
            ray.origin = player.GetComponentInChildren<CameraController>().transform.position;
            ray.direction = player.GetComponentInChildren<CameraController>().transform.forward;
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
