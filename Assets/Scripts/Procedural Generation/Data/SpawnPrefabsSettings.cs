using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
[CreateAssetMenu()]
public class SpawnPrefabsSettings : ScriptableObject
{
    public LayerMask mask;
    public int rejectionSamples = 30;
    public List<GameObject> prefabs = new List<GameObject>();
    public List<PrefabsAndProperties> prefabsAndProperties;
}
[Serializable]
public struct PrefabsAndProperties
{
    public string name;
    public GameObject prefab;
    public float prefabRadius;
    public int preferedAmount;
    [RangeAttribute (0, 1)]
    public float influenceWeight;
}