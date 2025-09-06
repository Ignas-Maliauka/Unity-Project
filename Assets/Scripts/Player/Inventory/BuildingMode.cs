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
    private GameObject mainCamera;
    public GameObject gameManager;
    private UIManager uiManager;
    private void Start()
    {
        player = GameObject.Find("Player");
        gameManager = GameObject.Find("Game Manager");
        mainCamera = GameObject.Find("Main Camera");
        uiManager = GameObject.Find("UI Manager").GetComponent<UIManager>();
        uiManager.AllUIOff();
    }
    void Update()
    {
        ray.origin = mainCamera.transform.position;
        ray.direction = mainCamera.transform.forward;
        if (Physics.Raycast(ray, out RaycastHit rayHit, 50, layerMasksForBuilding))
        {
            transform.position = new Vector3(rayHit.point.x, rayHit.point.y + 1f, rayHit.point.z);
        }
        //if left click, place it down
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            player.GetComponent<PlayerInput>().placementUnlock();
            gameObject.GetComponent<Renderer>().material = structureMaterial;
            GetComponent<BoxCollider>().enabled = true;
            GetComponent<BuildingMode>().enabled = false;
            //This might be a problem that would need a solution
            //gameManager.GetComponent<GameManager>().reBakeNav();
        }
        //if right click, cancel and refund structure
        else if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            gameManager.GetComponent<InventoryManager>().createItem(gameObject.GetComponent<Id>().item);
            player.GetComponent<PlayerInput>().placementUnlock();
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
