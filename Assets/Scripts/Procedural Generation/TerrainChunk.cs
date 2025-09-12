using System;
using Unity.AI.Navigation;
using UnityEngine;

public class TerrainChunk
{
    public static int chunksLoaded = 0;
    const float colliderGenerationDistanceThreshold = 5000;
    public event System.Action<TerrainChunk, bool> onVisibilityChanged;
    public Vector2 coord;


    //private GameObject navMeshObject;
    //private NavMeshSurface surface;

    GameObject meshObject;
    Vector2 sampleCentre;
    Bounds bounds;

    MeshRenderer meshRenderer;
    MeshFilter meshFilter;
    MeshCollider meshCollider;

    lodInfo[] detailLevels;
    LODMesh[] lodMeshes;
    int colliderLODIndex;

    HeightMap heightMap;
    bool heightMapReceived;
    int previousLODIndex = -1;
    bool hasSetCollider;
    float maxViewDst;

    HeightMapSettings heightMapSettings;
    MeshSettings meshSettings;
    Transform viewer;
    SpawnPrefabsSettings spawnPrefabsSettings;
    public TerrainChunk(Vector2 coord, HeightMapSettings heightMapSettings, MeshSettings meshSettings, lodInfo[] detailLevels, int colliderLODIndex, Transform parent, Transform viewer, Material material, SpawnPrefabsSettings spawnPrefabsSettings)
    {

        this.coord = coord;
        this.detailLevels = detailLevels;
        this.colliderLODIndex = colliderLODIndex;
        this.heightMapSettings = heightMapSettings;
        this.meshSettings = meshSettings;
        this.viewer = viewer;
        this.spawnPrefabsSettings = spawnPrefabsSettings;

        sampleCentre = coord * meshSettings.meshWorldSize / meshSettings.meshScale;
        Vector2 position = coord * meshSettings.meshWorldSize;
        bounds = new Bounds(position, Vector2.one * meshSettings.meshWorldSize);

        // object assigning
        meshObject = new GameObject("Terrain Chunk" + coord);
        meshRenderer = meshObject.AddComponent<MeshRenderer>();
        meshFilter = meshObject.AddComponent<MeshFilter>();
        meshCollider = meshObject.AddComponent<MeshCollider>();
        meshRenderer.material = material;
        meshObject.layer = 7;
        meshObject.isStatic = true;

        




        meshObject.transform.position = new Vector3(position.x, 0, position.y);
        meshObject.transform.parent = parent;
        SetVisible(false);

        lodMeshes = new LODMesh[detailLevels.Length];
        for (int i = 0; i < detailLevels.Length; i++)
        {
            lodMeshes[i] = new LODMesh(detailLevels[i].lod);
            lodMeshes[i].updateCallback += UpdateTerrainChunk;
            if (i == colliderLODIndex)
            {
                lodMeshes[i].updateCallback += updateCollisionMesh;
            }
        }

        
        maxViewDst = detailLevels[detailLevels.Length - 1].visibleDistanceThreshold;

    }
    //public void LoadNavMesh()
    //{
    //    Debug.Log("navMeshLoaded");
    //    //navmesh configuration
    //    navMeshObject = new GameObject("ChunkNavMesh");
    //    navMeshObject.transform.parent = meshObject.transform;
    //    navMeshObject.AddComponent<NavMeshSurface>();
    //    surface = navMeshObject.GetComponent<NavMeshSurface>();
    //    surface.BuildNavMesh();
    //}
    public void CreateObjects()
    {
        //Debug.LogWarning("FROM LOD MESH" + meshObject.name);

        //meshObject.AddComponent<SpawnPrefabsOnTerrain>().settings = spawnPrefabsSettings;
        //meshObject.AddComponent<SpawnPrefabsOnTerrain>().chunkSize = meshSettings.meshWorldSize;

    }
    public void Load()
    {
        ThreadedDataRequester.requestData(() => HeightMapGenerator.generateHeightMap(meshSettings.numVertPerLine, meshSettings.numVertPerLine, heightMapSettings, sampleCentre), OnHeightMapReceived);
    }



    void OnHeightMapReceived(object heightMapObject)
    {
        heightMap = (HeightMap)heightMapObject;
        heightMapReceived = true;

        UpdateTerrainChunk();
    }

    Vector2 viewerPosition
    {
        get
        {
            return new Vector2(viewer.position.x, viewer.position.z);
        }
    }


    public void UpdateTerrainChunk()
    {
        if (heightMapReceived)
        {
            float viewerDstFromNearestEdge = Mathf.Sqrt(bounds.SqrDistance(viewerPosition));

            bool wasVisible = IsVisible();
            bool visible = viewerDstFromNearestEdge <= maxViewDst;

            if (visible)
            {
                int lodIndex = 0;

                for (int i = 0; i < detailLevels.Length - 1; i++)
                {
                    if (viewerDstFromNearestEdge > detailLevels[i].visibleDistanceThreshold)
                    {
                        lodIndex = i + 1;
                    }
                    else
                    {
                        break;
                    }
                }
                if (lodIndex != previousLODIndex)
                {
                    LODMesh lodMesh = lodMeshes[lodIndex];
                    
                    if (lodMesh.hasMesh)
                    {
                        previousLODIndex = lodIndex;
                        meshFilter.mesh = lodMesh.mesh;
                    }
                    else if (!lodMesh.hasRequestedMesh)
                    {
                        if (lodIndex == 0)
                        {
                            //Debug.LogWarning("creating MEsh");
                            lodMesh.RequestMesh(heightMap, meshSettings, CreateObjects, true);//, LoadNavMesh
                        }
                        //lodMesh.RequestMesh(heightMap, meshSettings);//, LoadNavMesh
                    }
                }


            }

            if (wasVisible != visible)
            {

                SetVisible(visible);
                if (onVisibilityChanged != null)
                {
                    onVisibilityChanged(this, visible);
                }
            }
        }
    }

    public void updateCollisionMesh()
    {
        if (!hasSetCollider)
        {
            float sqrDstFromViewerToEdge = bounds.SqrDistance(viewerPosition);

            if (sqrDstFromViewerToEdge < detailLevels[colliderLODIndex].sqrVisibleDstThreshold)
            {
                if (!lodMeshes[colliderLODIndex].hasRequestedMesh)
                {
                    lodMeshes[colliderLODIndex].RequestMesh(heightMap, meshSettings);
                }
            }

            if (sqrDstFromViewerToEdge < colliderGenerationDistanceThreshold * colliderGenerationDistanceThreshold)
            {
                if (lodMeshes[colliderLODIndex].hasMesh)
                {
                    meshCollider.sharedMesh = lodMeshes[colliderLODIndex].mesh;
                    hasSetCollider = true;
                }
            }
        }
    }

    public void SetVisible(bool visible)
    {
        meshObject.SetActive(visible);
    }

    public bool IsVisible()
    {
        return meshObject.activeSelf;
    }

}

class LODMesh
{

    public Mesh mesh;
    public bool hasRequestedMesh;
    public bool hasMesh;
    int lod;
    public event System.Action updateCallback;
    public bool mainMesh = false;
    private Action CreateObjects;
    public LODMesh(int lod)
    {
        this.lod = lod;
    }

    void OnMeshDataReceived(object meshDataObject)
    {

        if (mainMesh) { CreateObjects(); 
            mainMesh = false;
        }
        
        mesh = ((MeshData)meshDataObject).createMesh();
        hasMesh = true;
        updateCallback();

        

    }

    public void RequestMesh(HeightMap heightMap, MeshSettings meshSettings, Action CreateObjects = null, bool mainLOD = false)
    {
        
        
        if (mainLOD)
        {
            mainMesh = true;
            this.CreateObjects = CreateObjects;
        //BakeNavMesh = loadNavMesh;
        }
        hasRequestedMesh = true;
        ThreadedDataRequester.requestData(() => MeshGenerator.generateTerrainMesh(heightMap.values, meshSettings, lod), OnMeshDataReceived);
    }

}