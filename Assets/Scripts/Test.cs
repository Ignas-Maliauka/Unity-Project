using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class Test : MonoBehaviour
{
    public float radius = 1;
    public Vector2 regionSize = Vector2.one;
    public int rejectionSamples = 30;
    public float displayRadius = 1;
    List<Vector2> points;
    Vector3 coords;
    private void OnValidate()
    {
        points = ProceduralObjectGeneration.GeneratePoints(radius, regionSize, coords, rejectionSamples);

    }
    private void Start()
    {
        Vector3 dir = new Vector3(transform.eulerAngles.normalized.x, transform.eulerAngles.normalized.y, transform.eulerAngles.normalized.z);
        foreach (Vector2 point in points)
        {
            coords = new Vector3(transform.position.x + point.x, transform.position.y + point.y, transform.position.z);
            Instantiate(GameObject.CreatePrimitive(PrimitiveType.Cube), coords, transform.rotation);

        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(regionSize / 2, regionSize);
        if(points != null)
        {
            foreach(Vector2 point in points)
            {
                Gizmos.DrawSphere(new Vector3(transform.position.x + point.x, transform.position.y + point.y, transform.position.z), displayRadius);

            }
        }
    }
}
