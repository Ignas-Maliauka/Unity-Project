using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;
using UnityEngine.UI;

public class SpawnPrefabsOnTerrain : MonoBehaviour
{
    public float chunkSize = 170;
    public SpawnPrefabsSettings settings;
    List<Vector3> points;
    Vector3 coords;
    void Start()
    {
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
                //GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Instantiate(settings.prefabs[0], hit.point, transform.rotation, transform);
                //prefab.transform.SetParent(transform);
                //prefab.transform.position = hit.point;
            }
        }
    }
}
