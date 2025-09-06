using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public GameObject inventoryGrid;
    public GameObject characterPanel;
    public GameObject containerPanel;
    public GameObject itemSlot;
    public int maxInventorySize;
    private GameObject Container;
    public List<Items> inventory = new List<Items>();
    private void Start()
    {
        //inventoryGrid.transform.parent.gameObject.SetActive(true);
        //inventoryGrid.transform.parent.gameObject.SetActive(false);
        //characterPanel.gameObject.SetActive(true);
        //characterPanel.gameObject.SetActive(false);
    }
    public bool ifIdExistsCreate(int id)
    {
        if (ScriptableItemDatabase.Instance.items[id])
        {
            createItem(ScriptableItemDatabase.Instance.items[id]);
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool createItem(Items item, int isFromStorage = 666)
    {
        Debug.Log(item);

        for (int i = 0; i < maxInventorySize; i++) 
        {
            if (inventory.Contains(item))
            {
                
            }
            else
            {
               inventory.Add(item);
                //inventoryGrid.transform.GetChild(i).GetComponent<ItemDisplay>().reinstantiate(itemList[itemId]);
                //if (isFromStorage != 666)
                //{
                //    Container.GetComponent<Storage>().removeItem(isFromStorage);
                //}
                return true;
            }
        }
        return false;
    }
    //public bool storeItem(int itemId)
    //{
    //    for (int i = 0; i < 15; i++)
    //    {
    //        int target = containerPanel.transform.GetChild(i).GetComponent<ItemDisplay>().id;
    //        if (target != 0)
    //        {

    //        }
    //        else
    //        {
    //            containerPanel.transform.GetChild(i).GetComponent<ItemDisplay>().reinstantiate(itemList[itemId]);
    //            Container.GetComponent<Storage>().itemList[i] = itemList[itemId];
    //            return true;
    //        }
    //    }
    //    return false;
    //}
    public void loadInventoryUI(List<Items> itemList, GameObject lastOpenedChest)
    {
        for (int i = 0; i < 15; i++)
        {
            containerPanel.transform.GetChild(i).GetComponent<ItemDisplay>().reinstantiate(itemList[i]);
            Container = lastOpenedChest;
        }
    }
    public void removeFromStorage(int siblingId)
    {
        Container.GetComponent<Storage>().removeItem(siblingId);
    }
    public bool findInInventory(Items item)
    {

        for(int i = 0; i < 20; i++)
        {
            if (inventoryGrid.transform.GetChild(i).GetComponent<ItemDisplay>().items == item)
            {
                return true;
            }
            
        }
        return false;
    }
    public int findInInventoryId(Items item)
    {

        for (int i = 0; i < 20; i++)
        {
            if (inventoryGrid.transform.GetChild(i).GetComponent<ItemDisplay>().items == item)
            {
                return i;
            }

        }
        return -1;
    }
    public bool removeFromInventory(Items item)
    {
        int target = findInInventoryId(item);
        if ( target == -1)
        {
            return false;
        }
        inventoryGrid.transform.GetChild(target).GetComponent<ItemDisplay>().clear();
        return true;
    }
} 