using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEditor.Progress;

public class InventoryManager : MonoBehaviour
{
    public GameObject inventoryGrid;
    public GameObject characterPanel;
    public GameObject containerPanel;
    public GameObject itemSlot;
    public int maxInventorySize;
    private GameObject Container;
    public List<Items> inventory = new List<Items>();
    private Items[] itemDatabase;
    private void Start()
    {
        itemDatabase = ScriptableItemDatabase.Instance.items;
        for (int i = 0; i < maxInventorySize; i++)
        {
            GameObject inventorySlot = Instantiate(itemSlot, inventoryGrid.transform);
            inventorySlot.name = i.ToString();
            inventory.Add(itemDatabase[0]);
        }
        inventoryGrid.transform.parent.gameObject.SetActive(true);
        inventoryGrid.transform.parent.gameObject.SetActive(false);
        characterPanel.gameObject.SetActive(true);
        characterPanel.gameObject.SetActive(false);
    }
    public bool ifIdExistsCreate(int id)
    {
        if (itemDatabase[id])
        {
            createItem(itemDatabase[id]);
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool createItem(Items item, int isFromStorage = 666)
    {
        if (item.id == 0)
        {
            return false;
        }

        for (int i = 0; i < maxInventorySize; i++)
        {
            if (inventory[i] == itemDatabase[0])
            {
                inventory[i] = item;
                ReloadItemDisplay();
                return true;
            }
        }
        //if (isFromStorage != 666)
        //{
        //    Container.GetComponent<Storage>().removeItem(isFromStorage);
        //}
        return false;
            
    }
    private void ReloadItemDisplay()
    {
        for (int i = 0; i < maxInventorySize; i++)
        {
            if(i < inventory.Count)
            {
                inventoryGrid.transform.GetChild(i).GetComponent<ItemDisplay>().reinstantiate(inventory[i]);
            }
            else
            {
                inventoryGrid.transform.GetChild(i).GetComponent<ItemDisplay>().reinstantiate(itemDatabase[0]);
            }
        }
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
        for (int i = 0; i < maxInventorySize; i++)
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
        if (inventory.Contains(item))
        {
            return true;
        }
        return false;
    }
    public bool removeFromInventory(Items item)
    {
        if (inventory.Contains(item))
        {
            inventory.Remove(item);
            return true;

        }
        return false;
    }
} 