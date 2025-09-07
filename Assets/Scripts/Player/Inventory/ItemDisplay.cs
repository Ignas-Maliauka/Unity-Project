using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDisplay : MonoBehaviour
{
    public Items item;
    

    public TextMeshProUGUI nameItem;
    public TextMeshProUGUI description;
    public Image objectSprite;
    public GameObject model;
    public GameObject buildingModel;
    public int id;
    public float durability;
    public Items.typeItem itemType;
    public GameObject itemViewModel;

    //public BuildingMode buildingMode;
    public enum equipmentSlot {none, RH, LH, Head, Torso, Backpack, Storage};
    public equipmentSlot Slot = equipmentSlot.none;
    private GameObject player;
    private void Awake()
    {
        player = GameObject.Find("Player");
        clear();
    }




    public void useItemDisplay()
    {
        if (Slot == equipmentSlot.none)
        {
            if (player.GetComponent<ItemUsage>().useItem(item, Slot, int.Parse(gameObject.name)))
            {
                clear();
                player.GetComponent<InventoryManager>().inventory[int.Parse(gameObject.name)] = ScriptableItemDatabase.Instance.items[0];
            }
        }
        else
        {
            if (player.GetComponent<ItemUsage>().useItem(item, Slot))
            {
                clear();
            }
        }
    }

    public void dropItemDisplay()
    {
        if (Slot == equipmentSlot.none)
        {
            if (player.GetComponent<ItemUsage>().dropItem(item, Slot, int.Parse(gameObject.name)))
            {
                clear();
            }
        }
        else
        {
            if (player.GetComponent<ItemUsage>().dropItem(item, Slot))
            {
                clear();
            }
        }
    }
    public void reinstantiate(Items newItem)
    {
        item = newItem;
        objectSprite.sprite = newItem.Sprite;
        nameItem.text = newItem.itemName;
        description.text = newItem.description;
        model = newItem.model;
        id = newItem.id;
        durability = newItem.durability;
        itemType = newItem.itemType;
        buildingModel = newItem.buildingModel;
        itemViewModel = newItem.itemViewModel;
    }
    public void clear()
    {
        reinstantiate(ScriptableItemDatabase.Instance.items[0]);
    }
}
