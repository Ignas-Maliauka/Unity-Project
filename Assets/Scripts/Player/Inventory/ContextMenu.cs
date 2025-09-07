using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ContextMenu : MonoBehaviour
{
    public ItemDisplay lastItem;
    public void Moved(ItemDisplay item)
    {
        transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = item.item.itemName;
        transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = item.item.description;
        lastItem = item;
    }
    public void clearItem()
    {
        lastItem.dropItemDisplay();
        gameObject.SetActive(false);
    }
    public void closeMenu()
    {
        gameObject.SetActive(false);
    }
}
