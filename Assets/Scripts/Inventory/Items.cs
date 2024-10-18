using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "NewUndefinedItem", menuName = "New Item" )]
public class Items : ScriptableObject
{
    public enum typeItem { Structure, Consumable, Material, Weapon}

    public int id = 0;
    public float durability = 100;
    public string itemName = "";
    public string description = "";
    public Sprite Sprite;
    public GameObject model;
    public GameObject buildingModel;
    public GameObject itemViewModel;
    public typeItem itemType;
}
