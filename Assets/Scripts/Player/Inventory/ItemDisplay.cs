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
    private InventoryManager inventoryManager;
    private void Awake()
    {
        player = GameObject.Find("Player");
        inventoryManager = player.GetComponent<InventoryManager>();
        clear();
    }




    public void useItem()
    {
        //    if (id == 0) { }//do nothing if the clicked item is empty
        //    else if (player.GetComponent<PlayerController>().uiManager.storage.gameObject.activeSelf && Slot == equipmentSlot.none)//move item if container open, and item is from inventoy
        //    {
        //        //if (inventoryManager.storeItem(id))
        //        //{
        //        //    clear();
        //        //}
        //    }
        //    else if (Slot == equipmentSlot.Storage)//if item is in container - move back to inventory
        //    {
        //        inventoryManager.createItem(id, transform.GetSiblingIndex());
        //        clear();
        //    }
        //    else if (itemType == Items.typeItem.Structure)//what to do with a structure
        //    {
        //        //do a placement mode
        //        if (buildingModel != null)
        //        {
        //            Instantiate(buildingModel);
        //            player.GetComponent<PlayerInput>().placementLock();
        //            //clear after going into placement mode, if canceled, create another item
        //            clear();

        //        }

        //    }
        //    else if (itemType == Items.typeItem.Consumable)//what to do with consumable (if this list is big, maybe add another script)
        //    {
        //        switch (id)
        //        {
        //            case 1:
        //                player.GetComponent<PlayerStats>().health += 50;

        //                break;
        //            default:
        //                Debug.Log("Consumable item doesn't exist");
        //                break;
        //        }
        //        clear();
        //    }
        //    else if (itemType == Items.typeItem.Weapon)//Equip weapon to the character
        //    {
        //        if (player.GetComponent<PlayerStats>().equipWeapon(id, itemViewModel) && Slot == equipmentSlot.none)
        //        {
        //            clear();
        //        }
        //        else if (Slot == equipmentSlot.RH)
        //        {
        //            inventoryManager.createItem(id);
        //            player.GetComponent<PlayerStats>().removeItem();
        //            clear();
        //        }
        //    }
    }

    public void dropItem()
    {
        if(item.id != 0 && Slot == equipmentSlot.Storage)
        {
            GameObject newItem = Instantiate(item.model, player.transform.TransformPoint(new Vector3(0, 0, 1)), player.transform.GetChild(0).rotation);//models drop in incorrect angles!                                                                                                              //new Quaternion(player.transform.GetChild(0).rotation.x, player.transform.rotation.y, player.transform.rotation.z, player.transform.rotation.w)
            Rigidbody rb = newItem.GetComponent<Rigidbody>();
            rb.AddRelativeForce(Vector3.forward * 7, ForceMode.Impulse);
            inventoryManager.removeFromStorage(transform.GetSiblingIndex());

            clear();
        }
        else if (item.id != 0)
        {
            GameObject newItem = Instantiate(item.model, player.transform.TransformPoint(new Vector3(0, 0, 1)), player.transform.GetChild(0).rotation);//models drop in incorrect angles!                                                                                                              //new Quaternion(player.transform.GetChild(0).rotation.x, player.transform.rotation.y, player.transform.rotation.z, player.transform.rotation.w)
            Rigidbody rb = newItem.GetComponent<Rigidbody>();
            rb.AddRelativeForce(Vector3.forward * 7, ForceMode.Impulse);
            clear();
            inventoryManager.inventory[(int.Parse(gameObject.name))] = ScriptableItemDatabase.Instance.items[0];
            if (Slot != equipmentSlot.none)// jeigu slot nera inventorius arba conteineris, removinti item || kai daugiau slotu bus, reiks cia pakeisti
            {
                player.GetComponent<PlayerStats>().removeItem();
            }
        }
    }
    //public void destroyItem()
    //{
    //    Destroy(gameObject);
    //}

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
