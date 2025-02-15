using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;
using UnityEngine.UI;

public class SpawnPrefabsOnTerrain : MonoBehaviour
{
    public float chunkSize = 170;
    public SpawnPrefabsSettings settings;
    List<Vector3> points = new List<Vector3>();
    Vector3 coords;
    void Start()
    {
        //Debug.Log("From spawning prefabs :))))");

        points = ProceduralObjectGeneration.GeneratePoints(settings.radius, settings.regionSize, settings.rejectionSamples);


        CreateObjects();
        
    }

    private void CreateObjects()
    {
        
        foreach (Vector3 point in points)
        {
            
            coords = new Vector3(transform.position.x + point.x - chunkSize / 2, transform.position.y + point.y + 100, transform.position.z + point.z - chunkSize / 2);
            //Instantiate(cube, coords, transform.rotation);
            Ray ray = new Ray(coords, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit hit, 200f, settings.mask))
            {
                Instantiate(settings.prefabs[Mathf.FloorToInt(Random.value * settings.prefabs.Count)], hit.point, Quaternion.Euler(0, Random.Range(0, 360), 0), transform);
            }
        }
        TerrainChunk.chunksLoaded++;
        TerrainGenerator.LoadNavMesh();
    }
}
