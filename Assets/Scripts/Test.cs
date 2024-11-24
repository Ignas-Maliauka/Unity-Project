using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.UIElements;

public class Test : MonoBehaviour
{
    public float radius = 1;
    public Vector2 regionSize = Vector2.one;
    public int rejectionSamples = 30;
    public float displayRadius = 1;
    List<Vector3> points;
    Vector3 coords;
    private void OnValidate()
    {
        if (radius < 2) { radius = 2;}
        if(regionSize.x > 200) {  regionSize.x = 200; }
        if(regionSize.y > 200) { regionSize.y = 200; }
        if (rejectionSamples > 50) {  rejectionSamples = 50;}
        points = ProceduralObjectGeneration.GeneratePoints(radius, regionSize, rejectionSamples);
    }
    private void Start()
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        foreach (Vector3 point in points)
        {
            coords = new Vector3(transform.position.x + point.x, transform.position.y + point.y, transform.position.z + point.z);
            Instantiate(cube, coords, transform.rotation, transform);

        }
    }
    private void OnDrawGizmos()
    {
        //Gizmos.DrawWireCube(regionSize / 2, regionSize);
        if(points != null)
        {
            foreach(Vector3 point in points)
            {
                Gizmos.DrawSphere(new Vector3(transform.position.x + point.x, transform.position.y + point.y, transform.position.z + point.z), displayRadius);

            }
        }
    }
}
