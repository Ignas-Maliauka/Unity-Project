using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Storage : MonoBehaviour
{
    public int cellSlots = 15; 
    private GameObject player;
    private InventoryManager inventoryManager;
    public List<Items> itemList = new List<Items>(15);
    public Items emptyItem;
    private void Start()
    {
        player = GameObject.Find("Player");
        inventoryManager = GameObject.Find("Game Manager").GetComponent<InventoryManager>();
        for(int i = 0; i < 15; i++)
        {
            itemList.Add(emptyItem);
        }
    }
    public void removeItem(int id)
    {
        itemList[id] = emptyItem;
 
    }
    public void loadInventory()
    {
        inventoryManager.loadInventoryUI(itemList, gameObject);

    }
}
