using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class RightClicking : MonoBehaviour
{
    public ItemDisplay item;
    public GameObject panel;
    public void OnMouseClick()
    {
        if (Input.GetMouseButtonUp(0))
        {
            // On Click left
            item.useItem();
        }
        if (Input.GetMouseButtonUp(1))
        {
            // On Click Right button
            //item.dropItem();
            if(item.id != 0)
            {
                panel.transform.position = transform.parent.position;
                panel.SetActive(true);
                panel.GetComponent<ContextMenu>().Moved(item);
            }
        }

    }
}
