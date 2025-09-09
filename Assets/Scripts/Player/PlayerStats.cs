using System;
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
    public Slider healthSlider;
    public Slider staminaSlider;
    [System.Serializable]

    public struct Afflictions 
    {
        //Injuries ----------------
        public int head;
        public int rightHand;
        public int leftHand;
        public int rightLeg;
        public int leftLeg;
        public int torso;

        //bleeding
        public float headBleed;
        public float rightHandBleed;
        public float leftHandBleed;
        public float rightLegBleed;
        public float leftLegBleed;
        public float torsoBleed;

        //afflictions ----------------
        public bool concusion;
        
    } ;
    public Afflictions playerState;

    
    [Header("Equiped Items")]
    public Items rightHand;
    public Items leftHand;
    public Items head;
    public Items chest;
    public Items backpack;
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
        ResetState();
        resetEquipment();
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
    private void FixedUpdate()
    {
        bleedCheck();

    }
    private void bleedCheck()
    {
        const float bleedBase = 0.5f;
        const float bleedDecay = 0.01f;

        if (playerState.headBleed > 0)
        {
            float decayAmount = (bleedBase + playerState.headBleed * bleedDecay) * Time.deltaTime;
            playerState.headBleed -= decayAmount;
            health -= decayAmount * 0.8f;
        }
        if (playerState.rightHandBleed != 0)
        {
            float decayAmount = (bleedBase + playerState.rightHandBleed * bleedDecay) * Time.deltaTime;
            playerState.rightHandBleed -= decayAmount;
            health -= decayAmount * 0.2f;
        }
        if (playerState.leftHandBleed != 0)
        {
            float decayAmount = (bleedBase + playerState.leftHand * bleedDecay) * Time.deltaTime;
            playerState.leftHandBleed -= decayAmount;
            health -= decayAmount * 0.2f;
        }
        if (playerState.rightLegBleed != 0)
        {
            float decayAmount = (bleedBase + playerState.rightLegBleed * bleedDecay) * Time.deltaTime;
            playerState.rightLegBleed -= decayAmount;
            health -= decayAmount * 0.3f;
        }
        if (playerState.leftLegBleed != 0)
        {
            float decayAmount = (bleedBase + playerState.leftLegBleed * bleedDecay) * Time.deltaTime;
            playerState.leftLegBleed -= decayAmount;
            health -= decayAmount * 0.3f;
        }
        if (playerState.torsoBleed != 0)
        {
            float decayAmount = (bleedBase + playerState.torsoBleed * bleedDecay) * Time.deltaTime;
            playerState.torsoBleed -= decayAmount;
            health -= decayAmount * 0.7f;
        }
    }
    public bool equipWeapon(Items item, GameObject model)
    {
        if (rightHand == ScriptableItemDatabase.Instance.items[0])
        {
            rightHand = item;
            rightHandSlot.GetComponent<ItemDisplay>().reinstantiate(item);
            viewModel = Instantiate(model, mainCamera.transform);
            return true;//everything ok!

        }
        else 
        {
            return false;//something exists!
        }
    }
    public void removeItem()
    {
        rightHand = ScriptableItemDatabase.Instance.items[0];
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
        playerState.headBleed = 0;
        playerState.rightHandBleed = 0;
        playerState.leftHandBleed = 0;
        playerState.rightLegBleed = 0;
        playerState.leftLegBleed = 0;
        playerState.torsoBleed = 0;

        //afflictions ----------------
        playerState.concusion = false;
    }
    public void resetEquipment()
    {
        rightHand = ScriptableItemDatabase.Instance.items[0];
        leftHand = ScriptableItemDatabase.Instance.items[0];
        head = ScriptableItemDatabase.Instance.items[0];
        chest = ScriptableItemDatabase.Instance.items[0];
        backpack = ScriptableItemDatabase.Instance.items[0];
}
}
