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
        List<PrefabsAndProperties> spawnObjects = new List<PrefabsAndProperties>();
        prefabs = prefabs.OrderByDescending(p => p.prefabRadius).ToList();

        int initialSeeds = 5;
        for (int i = 0; i < initialSeeds; i++)
        {
            Vector2 seed = new Vector2(Random.value * sampleRegionSize.x, Random.value * sampleRegionSize.y);
            spawnPoints.Add(seed);
            spawnObjects.Add(prefabs[Random.Range(0, prefabs.Count)]);
        }
        while (spawnPoints.Count > 0)
        {
            int spawnIndex = Random.Range(0, spawnPoints.Count);
            Vector2 spawnCentre = spawnPoints[spawnIndex];
            PrefabsAndProperties prefab;
   
                if (spawnObjects[spawnIndex].influenceWeight > Random.value)
                {
                    prefab = spawnObjects[spawnIndex];
                }
                else
                {
                    prefab = prefabs[Random.Range(0, prefabs.Count)];
                }
            


            float radius = prefab.prefabRadius;

            if (prefab.preferedAmount == 0) { break; }

            bool candidateAccepted = false;
            for (int j = 0; j < numSamplesBeforeRejection; j++)
            {
                float angle = Random.value * Mathf.PI * 2;
                Vector2 dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                float clusterBias = spawnObjects[spawnIndex].influenceWeight;
                Vector2 candidateDist;
                if (Random.value < clusterBias)
                {
                    // generate candidate closer
                    candidateDist = spawnCentre + dir * Random.Range(radius, radius * 2);
                }
                else
                {
                    // generate farther
                    candidateDist = spawnCentre + dir * Random.Range(radius * 1.5f, radius * 2.5f);
                }

                GeneratedPointPrefabs candidate;
                candidate.radius = radius;
                candidate.prefab = prefab.prefab;
                candidate.point = candidateDist;
                candidate.weight = prefab.influenceWeight;
                if (IsValid(candidate, sampleRegionSize, radius, points))
                {
                    prefab.preferedAmount--;
                    points.Add(candidate);
                    spawnPoints.Add(candidate.point);
                    spawnObjects.Add(prefab);
                    candidateAccepted = true;
                    break;
                }
            }
            if (!candidateAccepted)
            {
                spawnPoints.RemoveAt(spawnIndex);
                spawnObjects.RemoveAt(spawnIndex);

            }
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
            float minDist = radius + points[i].radius;

            if (sqrDistance < minDist * minDist)
            {
                return false;
            }

        }

        return true;
    }
}

public struct GeneratedPointPrefabs
{
    public Vector2 point;
    public GameObject prefab;
    public float radius;
    public float weight;
}