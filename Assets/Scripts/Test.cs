using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.UIElements;

public static class Test
{
    public static LayerMask mask;
    public static float radius = 1;
    public static Vector2 regionSize = Vector2.one;
    public static int rejectionSamples = 30;
    public static float displayRadius = 1;


    //private void OnValidate()
    //{
    //    if (radius < 2) { radius = 2;}
    //    if(regionSize.x > 200) {  regionSize.x = 200; }
    //    if(regionSize.y > 200) { regionSize.y = 200; }
    //    if (rejectionSamples > 50) {  rejectionSamples = 50;}
    //    points = ProceduralObjectGeneration.GeneratePoints(radius, regionSize, rejectionSamples);
    //}

    //private void OnDrawGizmos()
    //{
    //    //Gizmos.DrawWireCube(regionSize / 2, regionSize);
    //    if(points != null)
    //    {
    //        foreach(Vector3 point in points)
    //        {
    //            Gizmos.DrawSphere(new Vector3(transform.position.x + point.x, transform.position.y + point.y, transform.position.z + point.z), displayRadius);

    //        }
    //    }
    //}

}
