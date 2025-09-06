using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItemDatabase", menuName = "New Item Database")]
public class ScriptableItemDatabase : ScriptableObject
{
    public Items[] items;

    private void Awake()
    {
        items = Resources.LoadAll<Items>("Items");
    }
    private static ScriptableItemDatabase _instance;
    public static ScriptableItemDatabase Instance
    {
        get
        {
            if (_instance == null)
                _instance = Resources.Load<ScriptableItemDatabase>("ItemDatabase");
            return _instance;
        }
    }

}
