using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingManager : MonoBehaviour
{
    public Items CraftableTarget;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI description;
    public Image image;
    public GameObject requiresPanel;
    public int materialsCount = 4;
    public List<Items> listOfMaterials = new List<Items>();
    private InventoryManager inventory;
    private void Start()
    {
        inventory = GameObject.Find("Game Manager").GetComponent<InventoryManager>();
        updateUi();
        updateRequiresPanel();
    }
    private void updateUi()
    {
        itemName.text = CraftableTarget.itemName;
        description.text = CraftableTarget.description;
        image.sprite = CraftableTarget.Sprite;
    }
    private void updateRequiresPanel()
    {
        for (int i = 0; i < materialsCount; i++)
        {
            if (i < listOfMaterials.Count)
            {
                requiresPanel.transform.GetChild(i).GetComponent<Image>().sprite = listOfMaterials[i].Sprite;
                requiresPanel.transform.GetChild(i).GetChild(0).GetComponent<TextMeshProUGUI>().text = listOfMaterials[i].itemName;
            }
            else
            {
                requiresPanel.transform.GetChild(i).gameObject.SetActive(false);
            }
        }
    }
    public void tryToCraft()
    {
        List<Items> ListToClear = new List<Items>(listOfMaterials);
        //find if items exist
        for (int i = 0; i < listOfMaterials.Count; i++)
        {
            if (inventory.findInInventory(ListToClear[i])){
            }
            else
            {
                return;
            }
            
        }
        //remove items from inventory
        for (int i = 0; i < listOfMaterials.Count; i++)
        {
            if (!inventory.removeFromInventory(ListToClear[i]))
            {
                Debug.Log("Couldnt clear an item from inventory :(");
                return;
            }
        }
        //add the crafted item into inventory
        inventory.createItem(ScriptableItemDatabase.Instance.items[CraftableTarget.id]);
        

    }
}
