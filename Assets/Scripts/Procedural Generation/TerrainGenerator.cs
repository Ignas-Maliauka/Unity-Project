using System;
using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{

    public int colliderLODIndex;

    public MeshSettings meshSettings;
    public HeightMapSettings heightMapSettings;
    public TextureData textureSettings;
    public SpawnPrefabsSettings spawnPrefabsSettings;

    private int fixedSizeTerrain;
    private static int expectedTerrainAmount;
    public lodInfo[] detailLevels;

    public Transform viewer;
    public Material mapMaterial;

    public int biomeAmount;
    public BiomeSettings biomes;
    public BiomePoints[] biomePoints;


    Dictionary<Vector2, TerrainChunk> terrainChunkDictionary = new Dictionary<Vector2, TerrainChunk>();
    private static SpawnPrefabsOnTerrain prefabSpawner;
    public static void checkIfAllGenerated()
    {
        if(TerrainChunk.generatedChunkCount == expectedTerrainAmount)
        {
            Debug.Log("All Terrain chunks are done generating");
            prefabSpawner.CreateObjects();
           
        }
    }
    private void OnDrawGizmos()
    {
        if (biomePoints != null)
        {
            foreach (BiomePoints point in biomePoints)
            {
                Vector3 coords = new Vector3(point.x, 150, point.y);
                Gizmos.DrawCube(coords, Vector3.one * point.biome.heightModification * 10);
            }
        }
    }
    private static NavMeshSurface surface;

    List<TerrainChunk> visibleTerrainChunks = new List<TerrainChunk>();
    //[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    //static void init()
    //{
    //    visibleTerrainChunks = new List<TerrainChunk>();
    //}
    private void Start()
    {
        TerrainChunk.generatedChunkCount = 0;
        fixedSizeTerrain = meshSettings.amountOfChunksExcludingMiddle;
        expectedTerrainAmount = 1 + fixedSizeTerrain * fixedSizeTerrain + fixedSizeTerrain * 4;
        textureSettings.ApplyToMaterial(mapMaterial);
        textureSettings.updateMeshHeights(mapMaterial, heightMapSettings.minHeight, heightMapSettings.maxHeight);
        prefabSpawner = gameObject.GetComponent<SpawnPrefabsOnTerrain>();

        float maxViewDistance = detailLevels[detailLevels.Length - 1].visibleDistanceThreshold;

        generateBiomes();

        generateTerrain();
        //generateObjects()
        //LoadNavMesh();
    }
    public static void LoadNavMesh(bool loadingByForce = false)
    {

        //if (TerrainChunk.chunksLoaded == 9 || loadingByForce)//change this when size changes
        //{
        //    Debug.Log("navMeshLoaded");
        //    //navmesh configuration
        //    surface = GameObject.Find("NavMeshLoader").GetComponent<NavMeshSurface>();
        //    surface.BuildNavMesh();
        //    TerrainChunk.chunksLoaded = 0;

        //}
    }
    private void generateBiomes()
    {
        biomePoints = BiomeNoise.generateBiomeNoise(170 + fixedSizeTerrain * 340, biomeAmount, biomes.biomes);

    }
    void generateTerrain()
    {

        for (int yOffset = -fixedSizeTerrain; yOffset <= fixedSizeTerrain; yOffset++)
        {
            for (int xOffset = -fixedSizeTerrain; xOffset <= fixedSizeTerrain; xOffset++)
            {
                Vector2 viewedChunkCoord = new Vector2(xOffset, yOffset);

                TerrainChunk newChunk = new TerrainChunk(viewedChunkCoord, heightMapSettings, meshSettings, detailLevels, colliderLODIndex, transform, viewer.transform, mapMaterial);
                terrainChunkDictionary.Add(viewedChunkCoord, newChunk);
                //newChunk.onVisibilityChanged += onVisibilityChanged;
                newChunk.Load(biomePoints);



            }
        }
    }
    void onVisibilityChanged(TerrainChunk chunk, bool visible)
    {
        if (visible)
        {
            visibleTerrainChunks.Add(chunk);
        }
        else
        {
            visibleTerrainChunks.Remove(chunk);
        }
    }

}
[System.Serializable]
public struct lodInfo
{
    [Range(0, MeshSettings.numberOfSupportedLOD - 1)]
    public int lod;
    public float visibleDistanceThreshold;

    public float sqrVisibleDstThreshold
    {
        get
        {
            return visibleDistanceThreshold * visibleDistanceThreshold;
        }
    }
}