using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PlayerStats : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public UIManager uiManager;
    public GameObject equipmentTab;
    private GameObject mainCamera;
    private List<Items> idList;
    public Slider healthSlider;
    public Slider staminaSlider;
    [Header("Equiped Items")]
    public int rightHand = 0;
    public int leftHand = 0;
    public int head = 0;
    public int chest = 0;
    public int backpack = 0;
    [Header("Equipment Slots")]
    public GameObject rightHandSlot;
    public GameObject leftHandSlot;
    public GameObject headSlot;
    public GameObject chestSlot;
    public GameObject backpackSlot;
    private GameObject viewModel;
    [Header("stats")]
    public float health;
    public float stamina;
    private void Start()
    {
        mainCamera = GameObject.Find("Main Camera");
        idList = inventoryManager.itemList;
    }
    private void Update()
    {
        // limiting stamina so it doesnt go out of bounds
        stamina = Mathf.Clamp(stamina, 0, 100); 
        health = Mathf.Clamp(health, 0, 100);

        staminaSlider.value = stamina;
        healthSlider.value = health;
        if (health <= 0)
        {
            uiManager.gameOverCall();
        }
    }


    public bool equipWeapon(int id, GameObject gunModel)
    {
        if (rightHand == 0)
        {
            rightHand = id;
            rightHandSlot.GetComponent<ItemDisplay>().reinstantiate(idList[id]);
            viewModel = Instantiate(gunModel, mainCamera.transform);
            return true;//everything ok!

        }
        else 
        {

            return false;//something exists!
        }
    }
    public void removeItem()
    {
        rightHand = 0;
        Destroy(viewModel.gameObject);
        viewModel = null;
    }
}
