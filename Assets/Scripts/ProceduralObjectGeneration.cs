using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ProceduralObjectGeneration
{
    public static List<Vector3> GeneratePoints(float radius, Vector2 sampleRegionSize, int numSamplesBeforeRejection = 30)
    {
        float cellSize = radius / Mathf.Sqrt(2);
        // grid with value of 0 = nothing, value of 1 = something at 0
        int[,] grid = new int[Mathf.CeilToInt(sampleRegionSize.x / cellSize), Mathf.CeilToInt(sampleRegionSize.y / cellSize)];
        List<Vector2> points = new List<Vector2>();
        List<Vector2> spawnPoints = new List<Vector2>();

        spawnPoints.Add(sampleRegionSize / 2);
        while (spawnPoints.Count > 0)
        {
            int spawnIndex = Random.Range(0, spawnPoints.Count);
            Vector2 spawnCentre = spawnPoints[spawnIndex];
            bool candidateAccepted = false;

            for(int i = 0; i < numSamplesBeforeRejection; i++)
            {
                float angle = Random.value * Mathf.PI * 2;
                Vector2 dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                Vector2 candidate = spawnCentre + dir * Random.Range(radius, 2 * radius);
                if (IsValid(candidate, sampleRegionSize, cellSize, radius, points, grid))
                {
                    points.Add(candidate);
                    spawnPoints.Add(candidate);
                    grid[(int)(candidate.x / cellSize), (int)(candidate.y / cellSize)] = points.Count;
                    candidateAccepted = true;
                    break;
                }
            }
            if (!candidateAccepted)
            {
                spawnPoints.RemoveAt(spawnIndex);
            }
        }
        List<Vector3> output = new List<Vector3>(points.Count);
        
            
        for (int j = 0; j < points.Count;j++ )
        {
            //List<MyStruct> list = {…};
            //MyStruct ms = list[0];
            //ms.Name = "MyStruct42";
            //list[0] = ms;
            Vector3 temp = new Vector3();
            temp.x = points[j].x;
            temp.z = points[j].y;
            output.Add(temp);
        }
        
        return output;
    }
    static bool IsValid(Vector2 candidate, Vector2 sampleRegionSize, float cellSize, float radius, List<Vector2> points, int[,] grid)
    {
        if(candidate.x >= 0 && candidate.x < sampleRegionSize.x && candidate.y >= 0 && candidate.y < sampleRegionSize.y)
        {
            int cellX = (int)(candidate.x / cellSize);
            int cellY = (int)(candidate.y / cellSize);
            int searchStartX = Mathf.Max(cellX - 2, 0);
            int searchEntX = Mathf.Min(cellX + 2, grid.GetLength(0) - 1);
            int searchStartY = Mathf.Max(cellY - 2, 0);
            int searchEntY = Mathf.Min(cellY + 2, grid.GetLength(1) - 1);
            for(int x = searchStartX; x<= searchEntX; x++)
            {
                for(int y = searchStartY; y <= searchEntY; y++)
                {
                    int pointIndex = grid[x, y] - 1;
                    if(pointIndex != -1)
                    {
                        float squareDistance = (candidate - points[pointIndex]).sqrMagnitude;
                        if(squareDistance < radius * radius)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        return false;
    }
}

