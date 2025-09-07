using UnityEngine;
using static ItemDisplay;
using static UnityEditor.Progress;
public class ItemUsage : MonoBehaviour
{
    private InventoryManager inventoryManager;
    private PlayerStats stats;

    private void Awake()
    {
        inventoryManager = gameObject.GetComponent<InventoryManager>();
        stats = gameObject.GetComponent<PlayerStats>();
    }
    public bool dropItem(Items item, equipmentSlot slot, int listNumber = -1)
    {
        if (item.id != 0 && slot == equipmentSlot.Storage)
        {
            GameObject newItem = Instantiate(item.model, gameObject.transform.TransformPoint(new Vector3(0, 0, 1)), gameObject.transform.GetChild(0).rotation);//models drop in incorrect angles!                                                                                                              //new Quaternion(player.transform.GetChild(0).rotation.x, player.transform.rotation.y, player.transform.rotation.z, player.transform.rotation.w)
            Rigidbody rb = newItem.GetComponent<Rigidbody>();
            rb.AddRelativeForce(Vector3.forward * 7, ForceMode.Impulse);
            inventoryManager.removeFromStorage(transform.GetSiblingIndex());

        }
        else if (item.id != 0)
        {
            GameObject newItem = Instantiate(item.model, gameObject.transform.TransformPoint(new Vector3(0, 0, 1)), gameObject.transform.GetChild(0).rotation);//models drop in incorrect angles!                                                                                                              //new Quaternion(player.transform.GetChild(0).rotation.x, player.transform.rotation.y, player.transform.rotation.z, player.transform.rotation.w)
            Rigidbody rb = newItem.GetComponent<Rigidbody>();
            rb.AddRelativeForce(Vector3.forward * 7, ForceMode.Impulse);
            if (slot != equipmentSlot.none)// jeigu slot nera inventorius arba conteineris, removinti item || kai daugiau slotu bus, reiks cia pakeisti
            {
                gameObject.GetComponent<PlayerStats>().removeItem();
            }
            else if(listNumber != -1)
            {
                inventoryManager.inventory[listNumber] = ScriptableItemDatabase.Instance.items[0];
            }
            else { return false; }
        }
        else
        {
            return false;
        }
        return true;
    }
    public bool useItem(Items item, equipmentSlot slot, int listNumber = -1)
    {
        if (item.id == 0) { return false; }//do nothing if the clicked item is empty
        //else if (player.GetComponent<PlayerController>().uiManager.storage.gameObject.activeSelf && Slot == equipmentSlot.none)//move item if container open, and item is from inventoy
        //{
            //if (inventoryManager.storeItem(id))
            //{
            //    clear();
            //}
        //}
        //else if (Slot == equipmentSlot.Storage)//if item is in container - move back to inventory
        //{
        //    inventoryManager.createItem(id, transform.GetSiblingIndex());
        //    clear();
        //}
        //else if (itemType == Items.typeItem.Structure)//what to do with a structure
        //{
        //    //do a placement mode
        //    if (buildingModel != null)
        //    {
        //        Instantiate(buildingModel);
        //        player.GetComponent<PlayerInput>().placementLock();
        //        //clear after going into placement mode, if canceled, create another item
        //        clear();

        //    }

        //}
        else if (item.itemType == Items.typeItem.Consumable)//what to do with consumable (if this list is big, maybe add another script)
        {
            switch (item.id)
            {
                case 2:
                    stats.health += 50;

                    return true;
                default:
                    Debug.Log("Consumable item doesn't exist");
                    return false;
            }
        }
        else if (item.itemType == Items.typeItem.Weapon)//Equip weapon to the character
        {
            if (slot == equipmentSlot.none)
            {
                if(stats.equipWeapon(item.id, item.itemViewModel))
                {
                    return true;
                }
            }
            else if (slot == equipmentSlot.RH || slot == equipmentSlot.LH)
            {
                inventoryManager.createItem(item);
                stats.removeItem();
                return true;
            }
        }
        return false;
    }
}
