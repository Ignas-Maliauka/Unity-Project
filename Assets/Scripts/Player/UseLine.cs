using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UseLine : MonoBehaviour
{
    public LayerMask chestLayerMask;

    public GameObject player;

    GameObject item;
    public int itemId;
    public InventoryManager inventoryManager;
    public GameObject containerInventory;
    bool somethingIS = false;


    void Update()
    {
        if (Input.GetKey(KeyCode.E) && somethingIS == true)// gal imanoma perkelti i onTriggerStay for perfomance??
        {
            // ContainerOpen();
            // do if createItem returns, then delete
            
            if (inventoryManager.createItem(itemId) == true)
            {
                Destroy(item);
                somethingIS = false;
            }
        }
        if (Input.GetKeyDown(KeyCode.E)){
            bool isChest = Physics.Raycast(transform.parent.position, transform.parent.forward, out RaycastHit rayHit, 2f, chestLayerMask);
            //Debug.DrawRay(transform.parent.position, transform.parent.forward) ;
            if (isChest)
            {
                player.GetComponent<PlayerController>().openContainer();
                rayHit.transform.gameObject.GetComponent<Storage>().loadInventory();
            }
        }
    }
    private void OnTriggerStay(Collider other)//maybe dont have triggerStay, may cause lag?
    {
        if (other.gameObject.tag == "Item")
        {
            //Debug.Log("useLine entered a trigger");
            somethingIS = true;
            itemId =other.gameObject.GetComponent<Id>().id;
            item = other.gameObject;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Item")
        {
            somethingIS = false;
            itemId = 0;
            item = other.gameObject;
            other.gameObject.GetComponent<Outline>().enabled = false;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Item")
        {
            other.gameObject.GetComponent<Outline>().enabled = true;
        }
    }
}
