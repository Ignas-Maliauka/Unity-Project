using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ContextMenu : MonoBehaviour
{
    public ItemDisplay lastItem;
    public void Moved(ItemDisplay item)
    {
        transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = item.nameItem.text;
        transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = item.description.text;
        lastItem = item;
    }
    public void clearItem()
    {
        lastItem.dropItem();
        gameObject.SetActive(false);
    }
    public void closeMenu()
    {
        gameObject.SetActive(false);
    }
}
