using UnityEngine;
using static ItemDisplay;
public class ItemUsage : MonoBehaviour
{
    private InventoryManager inventoryManager;

    private void Awake()
    {
        inventoryManager = gameObject.GetComponent<InventoryManager>();
    }
    public bool dropItem(Items item, equipmentSlot slot, int listNumber)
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
            inventoryManager.inventory[listNumber] = ScriptableItemDatabase.Instance.items[0];
            if (slot != equipmentSlot.none)// jeigu slot nera inventorius arba conteineris, removinti item || kai daugiau slotu bus, reiks cia pakeisti
            {
                gameObject.GetComponent<PlayerStats>().removeItem();
            }
        }
        else
        {
            return false;
        }
        return true;
    }
}
