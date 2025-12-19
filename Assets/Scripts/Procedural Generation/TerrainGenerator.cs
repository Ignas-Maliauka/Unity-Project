using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    const float viewerMoveThresholdChunkUpdate = 25f;
    const float sqrViewerMoveThresholdChunkUpdate = viewerMoveThresholdChunkUpdate * viewerMoveThresholdChunkUpdate;

    public int colliderLODIndex;
    Vector2 viewerPostitionOld;

    public MeshSettings meshSettings;
    public HeightMapSettings heightMapSettings;
    public TextureData textureSettings;
    public SpawnPrefabsSettings spawnPrefabsSettings;

    private int fixedSizeTerrain;
    private static int expectedTerrainAmount;
    public lodInfo[] detailLevels;

    public Transform viewer;
    public Material mapMaterial;

    Vector2 viewerPosition;
    int chunksVisibleInViewDistance;

    Dictionary<Vector2, TerrainChunk> terrainChunkDictionary = new Dictionary<Vector2, TerrainChunk>();
    private static SpawnPrefabsOnTerrain prefabSpawner;
    static Vector2[] test;
    public static void checkIfAllGenerated()
    {
        if(TerrainChunk.generatedChunkCount == expectedTerrainAmount)
        {
            Debug.Log("All Terrain chunks are done generating");
            //prefabSpawner.CreateObjects();
            test = BiomeNoise.generateBiomeNoise(510, 10);
           
        }
    }
    private void OnDrawGizmos()
    {
        if (test != null)
        {
            foreach (Vector2 point in test)
            {
                Vector3 coords = new Vector3(point.x - (170 + meshSettings.amountOfChunksExcludingMiddle * 340 /2), 150, point.y - (170 + meshSettings.amountOfChunksExcludingMiddle * 340 /2 ));
                Gizmos.DrawCube(coords, Vector3.one * 10);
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
        chunksVisibleInViewDistance = Mathf.RoundToInt(maxViewDistance / meshSettings.meshWorldSize);
        generateTerrain();
        //LoadNavMesh();
    }
    public static void LoadNavMesh(bool loadingByForce = false)
    {

        if (TerrainChunk.chunksLoaded == 9 || loadingByForce)//change this when size changes
        {
            Debug.Log("navMeshLoaded");
            //navmesh configuration
            surface = GameObject.Find("NavMeshLoader").GetComponent<NavMeshSurface>();
            surface.BuildNavMesh();
            TerrainChunk.chunksLoaded = 0;

        }
    }
    private void Update()
    {
        //viewerPosition = new Vector2(viewer.position.x, viewer.position.z);

        //if (viewerPosition != viewerPostitionOld)
        //{
        //    foreach(TerrainChunk chunk in visibleTerrainChunks)
        //    {
        //        chunk.updateCollisionMesh();
        //    }
        //}
        //if ((viewerPostitionOld - viewerPosition).sqrMagnitude > sqrViewerMoveThresholdChunkUpdate){
        //    viewerPostitionOld = viewerPosition;
        //    generateTerrain();
        //}
        //int currentChunkCoorX = Mathf.RoundToInt(viewerPosition.x / meshSettings.meshWorldSize);
        //int currentChunkCoorY = Mathf.RoundToInt(viewerPosition.y / meshSettings.meshWorldSize);
    }
    void generateTerrain()
    {
        //HashSet<Vector2> alreadyUpdatedChunkCoords = new HashSet<Vector2>();
        //for (int i = visibleTerrainChunks.Count - 1; i >= 0; i--)
        //{
        //    alreadyUpdatedChunkCoords.Add(visibleTerrainChunks[i].coord);
        //    visibleTerrainChunks[i].UpdateTerrainChunk();
        //}


        //int currentChunkCoorX = Mathf.RoundToInt(viewerPosition.x / meshSettings.meshWorldSize);
        //int currentChunkCoorY = Mathf.RoundToInt(viewerPosition.y / meshSettings.meshWorldSize);

        //for (int yOffset = - chunksVisibleInViewDistance; yOffset <= chunksVisibleInViewDistance; yOffset++)
        //{
        //    for (int xOffset = -chunksVisibleInViewDistance; xOffset <= chunksVisibleInViewDistance; xOffset++)
        //    {
        //        Vector2 viewedChunkCoord = new Vector2(currentChunkCoorX + xOffset, currentChunkCoorY + yOffset);
        //        if (!alreadyUpdatedChunkCoords.Contains(viewedChunkCoord))
        //        {

        //            if (terrainChunkDictionary.ContainsKey(viewedChunkCoord))
        //            {
        //                terrainChunkDictionary[viewedChunkCoord].UpdateTerrainChunk();
        //            }
        //            else if (viewedChunkCoord.x <= fixedSizeTerrain && viewedChunkCoord.y <= fixedSizeTerrain && viewedChunkCoord.x >= -fixedSizeTerrain && viewedChunkCoord.y >= -fixedSizeTerrain)
        //            {
        //                TerrainChunk newChunk = new TerrainChunk(viewedChunkCoord,heightMapSettings, meshSettings, detailLevels, colliderLODIndex, transform, viewer.transform, mapMaterial, spawnPrefabsSettings);
        //                terrainChunkDictionary.Add(viewedChunkCoord, newChunk);
        //                newChunk.onVisibilityChanged += onVisibilityChanged;
        //                newChunk.Load();

        //            }
        //        }
        //    }
        //}
        for (int yOffset = -fixedSizeTerrain; yOffset <= fixedSizeTerrain; yOffset++)
        {
            for (int xOffset = -fixedSizeTerrain; xOffset <= fixedSizeTerrain; xOffset++)
            {
                Vector2 viewedChunkCoord = new Vector2(xOffset, yOffset);

                TerrainChunk newChunk = new TerrainChunk(viewedChunkCoord, heightMapSettings, meshSettings, detailLevels, colliderLODIndex, transform, viewer.transform, mapMaterial);
                terrainChunkDictionary.Add(viewedChunkCoord, newChunk);
                //newChunk.onVisibilityChanged += onVisibilityChanged;
                newChunk.Load();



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