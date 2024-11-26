using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpawnPrefabsOnTerrain : MonoBehaviour
{
    public float chunkSize = 170;
    public  LayerMask mask;
    public  float radius = 10;
    public  Vector2 regionSize = new Vector2(170, 170);
    public  int rejectionSamples = 30;
    public float displayRadius = 1;
    List<Vector3> points;
    Vector3 coords;
    void Start()
    {
        points = ProceduralObjectGeneration.GeneratePoints(radius, regionSize, rejectionSamples);
        CreateObjects();
    }

    private void CreateObjects()
    {
        Debug.Log("it happened");
        GameObject cube;
        cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        foreach (Vector3 point in points)
        {
            coords = new Vector3(transform.position.x + point.x - chunkSize / 2, transform.position.y + point.y + 100, transform.position.z + point.z - chunkSize / 2);
            Instantiate(cube, coords, transform.rotation);
            Ray ray = new Ray(coords, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit hit, 200f, 128))
            {
                //Instantiate(cube, hit.transform, transform);
                Debug.Log(hit.transform.name);
                Instantiate(cube, hit.point, transform.rotation);
            }
        }
    }
    //private void OnDrawGizmos()
    //{
    //    //Gizmos.DrawWireCube(regionSize / 2, regionSize);
    //    if (points != null)
    //    {
    //        foreach (Vector3 point in points)
    //        {
    //            Gizmos.DrawSphere(new Vector3(transform.position.x + point.x - 85, transform.position.y + point.y + 100, transform.position.z + point.z - 85), displayRadius);

    //        }
    //    }
    //}
}
