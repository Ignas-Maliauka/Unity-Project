using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu()]
public class SpawnPrefabsSettings : ScriptableObject
{
    public LayerMask mask;
    public float radius = 10;
    public Vector2 regionSize = new Vector2(170, 170);
    public int rejectionSamples = 30;
    public List<GameObject> prefabs = new List<GameObject>();
}
