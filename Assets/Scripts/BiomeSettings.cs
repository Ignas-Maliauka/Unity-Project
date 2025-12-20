using NUnit.Framework;
using System;
using UnityEngine;
[CreateAssetMenu()]
public class BiomeSettings : ScriptableObject
{
    public Biome[] biomes;
}
[Serializable]
public struct Biome
{
    public string name;
    public AnimationCurve curve;
    public float heightModification;
    public float spawningWeight;
}