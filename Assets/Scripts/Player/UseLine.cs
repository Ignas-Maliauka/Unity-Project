using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UseLine : MonoBehaviour
{
    public LayerMask chestLayerMask;

    public GameObject player;

    GameObject item;
    private Items itemId;
    private InventoryManager inventoryManager;
    public GameObject containerInventory;
    public UIManager UImanager;
    private bool somethingIS = false;

    private void Awake()
    {
        inventoryManager = GameObject.Find("Player").GetComponent<InventoryManager>();
    }
    public void Interacted()
    {
        if(somethingIS == true)
        {
            if (inventoryManager.createItem(itemId))
            {

                Destroy(item);
                somethingIS = false;
            }
        }
        else
        {
            bool isChest = Physics.Raycast(transform.parent.position, transform.parent.forward, out RaycastHit rayHit, 2f, chestLayerMask);
            //Debug.DrawRay(transform.parent.position, transform.parent.forward) ;
            if (isChest)
            {
                UImanager.openContainer();
                rayHit.transform.gameObject.GetComponent<Storage>().loadInventory();
            }
        }
    }
    private void OnTriggerStay(Collider other)//maybe dont have triggerStay, may cause lag?
    {
        if (other.gameObject.tag == "Item")
        {
            //Debug.Log("useLine stayed a trigger");
            somethingIS = true;
            itemId =other.gameObject.GetComponent<Id>().item;
            item = other.gameObject;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Item")
        {
            //Debug.Log("useLine left a trigger");

            somethingIS = false;
            itemId = null;
            item = other.gameObject;
            other.gameObject.GetComponent<Outline>().enabled = false;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Item")
        {
            //Debug.Log("useLine entered a trigger");

            other.gameObject.GetComponent<Outline>().enabled = true;
        }
    }
}
