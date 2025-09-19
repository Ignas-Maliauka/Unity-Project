using System.Collections.Generic;
using UnityEngine;

public class SpawnPrefabsOnTerrain : MonoBehaviour
{
    private float chunkSize;
    public SpawnPrefabsSettings settings;
    public MeshSettings meshSettings;
    List<Vector3> points = new List<Vector3>();
    Vector3 coords;
    private Vector2 regionSize;
    void Start()
    {
        chunkSize = 170 + meshSettings.amountOfChunksExcludingMiddle * 340;
        regionSize = new Vector2(chunkSize, chunkSize);
        points = ProceduralObjectGeneration.GeneratePoints(settings.radius, regionSize, settings.rejectionSamples);



    }

    public void CreateObjects()
    {
        foreach (Vector3 point in points)
        {
            //    coords = new Vector3(transform.position.x + point.x - chunkSize / 2, transform.position.y + point.y + 100, transform.position.z + point.z - chunkSize / 2);
            //    //Instantiate(cube, coords, transform.rotation);
            //    Ray ray = new Ray(coords, Vector3.down);
            //    if (Physics.Raycast(ray, out RaycastHit hit, 200f, settings.mask))
            //    {
            //        Instantiate(settings.prefabs[Mathf.FloorToInt(Random.value * settings.prefabs.Count)], hit.point, Quaternion.Euler(0, Random.Range(0, 360), 0), transform);
            //    }
        }
        //TerrainChunk.chunksLoaded++;
        //TerrainGenerator.LoadNavMesh();
    }
    private void OnValidate()
    {
        points = ProceduralObjectGeneration.GeneratePoints(settings.radius, regionSize, settings.rejectionSamples);
    }
    private void OnDrawGizmos()
    {
        if (points != null)
        {
            foreach (Vector3 point in points)
            {
                coords = new Vector3(point.x - chunkSize / 2, point.y + 150, point.z - chunkSize / 2);
                Gizmos.DrawSphere(coords, 1f);
            }
        }
    }
}
