using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class RightClicking : MonoBehaviour
{
    private ItemDisplay item;
    private GameObject panel;
    private void Start()
    {
        item = transform.parent.GetComponent<ItemDisplay>();
        GameObject canvas = GameObject.Find("Main Canvas");
        panel = canvas.transform.Find("Contextual Menu").gameObject;
    }
    public void OnMouseClick()
    {
        if (Input.GetMouseButtonUp(0))
        {
            // On Click left
            item.useItemDisplay();
        }
        if (Input.GetMouseButtonUp(1))
        {
            // On Click Right button
            //item.dropItem();
            if(item.item.id != 0)
            {
                panel.transform.position = transform.parent.position;
                panel.SetActive(true);
                panel.GetComponent<ContextMenu>().Moved(item);
            }
        }

    }
}
