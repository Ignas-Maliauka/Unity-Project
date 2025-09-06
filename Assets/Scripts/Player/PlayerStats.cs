using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PlayerStats : MonoBehaviour
{
    private InventoryManager inventoryManager;
    public UIManager uiManager;
    public GameObject equipmentTab;
    private GameObject mainCamera;
    private List<Items> idList;
    public Slider healthSlider;
    public Slider staminaSlider;

    public struct Afflictions 
    {
        //Injuries ----------------
        //bools
        public int head;
        public int rightHand;
        public int leftHand;
        public int rightLeg;
        public int leftLeg;
        public int torso;

        //bleeding
        public bool headBleed;
        public bool rightHandBleed;
        public bool leftHandBleed;
        public bool rightLegBleed;
        public bool leftLegBleed;
        public bool torsoBleed;

        //afflictions ----------------
        public bool concusion;
        
    } ;
    public Afflictions playerState;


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
        inventoryManager = GetComponent<InventoryManager>();
        idList = inventoryManager.itemList;
        ResetState();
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
    public void ResetState()
    {
        //Injury
        playerState.head = 100;
        playerState.rightHand = 100; 
        playerState.leftHand = 100; 
        playerState.rightLeg = 100; 
        playerState.leftLeg = 100;
        playerState.torso = 100; 

        //bleeding
        playerState.headBleed = false;
        playerState.rightHandBleed = false;
        playerState.leftHandBleed = false;
        playerState.rightLegBleed = false;
        playerState.leftLegBleed = false;
        playerState.torsoBleed = false;

        //afflictions ----------------
        playerState.concusion = false;
}
}
