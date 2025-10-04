using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ProceduralObjectGeneration
{
    public static List<GeneratedPointPrefabs> GeneratePoints(Vector2 sampleRegionSize, List<PrefabsAndProperties> prefabs, int numSamplesBeforeRejection = 30)
    {
        List<GeneratedPointPrefabs> points = new List<GeneratedPointPrefabs>();
        List<Vector2> spawnPoints = new List<Vector2>();
        prefabs = prefabs.OrderByDescending(p => p.prefabRadius).ToList();

        spawnPoints.Add(sampleRegionSize / 2);
        for (int i = 0; i < prefabs.Count; i++) {
            PrefabsAndProperties prefab = prefabs[i];
            float radius = prefab.prefabRadius;
            int maxObjects = prefab.preferedAmount;
            for(int k = 0; k < points.Count; k++)
            {
                spawnPoints.Add(points[k].point);
            }
            while (spawnPoints.Count > 0)
            {
                if(maxObjects == 0) { break; }
                int spawnIndex = Random.Range(0, spawnPoints.Count);
                Vector2 spawnCentre = spawnPoints[spawnIndex];
                bool candidateAccepted = false;
                for (int j = 0; j < numSamplesBeforeRejection; j++)
                {
                    float angle = Random.value * Mathf.PI * 2;
                    Vector2 dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                    Vector2 candidateDist = spawnCentre + dir * Random.Range(radius, 2 * radius);

                    GeneratedPointPrefabs candidate;
                    candidate.radius = radius;
                    candidate.prefab = prefab.prefab;
                    candidate.point = candidateDist;
                    candidate.weight = prefab.influenceWeight;
                    if (IsValid(candidate, sampleRegionSize, radius, points))
                    {
                        maxObjects--;
                        points.Add(candidate);
                        spawnPoints.Add(candidate.point);
                        //grid[(int)(candidate.x / cellSize), (int)(candidate.y / cellSize)] = points.Count;
                        candidateAccepted = true;
                        break;
                    }
                }
                if (!candidateAccepted)
                {
                    spawnPoints.RemoveAt(spawnIndex);
                }
            }
        }
        for(int j = 0;j < points.Count; j++)
        {
            Debug.Log(points[j].prefab);

        }
        return points;
    }
    private static bool IsValid(GeneratedPointPrefabs candidate, Vector2 sampleRegionSize, float radius, List<GeneratedPointPrefabs> points)
    {
        if (candidate.point.x < 0 || candidate.point.x >= sampleRegionSize.x ||
            candidate.point.y < 0 || candidate.point.y >= sampleRegionSize.y)
        {
            return false;
        }
        for (int i = 0; i < points.Count; i++)
        {
            float sqrDistance = (candidate.point - points[i].point).sqrMagnitude;
            if (sqrDistance < radius * points[i].radius)
            {
                return false;
            }
            float totalWeight = 0.5f;
            if (candidate.prefab == points[i].prefab) { totalWeight -= points[i].weight; }
            if (Random.value < totalWeight)
            {
                return false;
            }
        }

        return true;
    }
}

public struct GeneratedPointPrefabs {
    public Vector2 point;
    public GameObject prefab;
    public float radius;
    public float weight;
}