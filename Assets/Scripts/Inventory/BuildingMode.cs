using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class BuildingMode : MonoBehaviour
{

    Ray ray = new Ray();
    public LayerMask layerMasksForBuilding;
    public Material structureMaterial;
    private GameObject player;
    public GameObject gameManager;
    private void Start()
    {
        player = GameObject.Find("Player");
        gameManager = GameObject.Find("Game Manager");
    }
    void Update()
    {
        ray.origin = player.GetComponentInChildren<CameraController>().transform.position;
        ray.direction = player.GetComponentInChildren<CameraController>().transform.forward;
        if (Physics.Raycast(ray, out RaycastHit rayHit, 50, layerMasksForBuilding))
        {
            transform.position = new Vector3(rayHit.point.x, rayHit.point.y + 1f, rayHit.point.z);
        }
        //if left click, place it down
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            player.GetComponent<PlayerController>().placementUnlock();
            gameObject.GetComponent<Renderer>().material = structureMaterial;
            GetComponent<BoxCollider>().enabled = true;
            GetComponent<BuildingMode>().enabled = false;
            //This might be a problem that would need a solution
            //gameManager.GetComponent<GameManager>().reBakeNav();
        }
        //if right click, cancel and refund structure
        else if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            gameManager.GetComponent<InventoryManager>().createItem(gameObject.GetComponent<Id>().id);
            player.GetComponent<PlayerController>().placementUnlock();
            Destroy(gameObject);
        }
    }
    private void FixedUpdate()
    {
        //rotate with R
        if (Input.GetKey(KeyCode.R))
        {
            transform.Rotate(new Vector3(0, 0, 3));
        }
    }
}
