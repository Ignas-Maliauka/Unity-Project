using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.Cinemachine;
using UnityEngine;

public static class HeightMapGenerator
{
    public static HeightMap generateHeightMap(int width, int height, HeightMapSettings settings, Vector2 sampleCentre, BiomePoints[] biomePoints)
    {
        float[,] values = Noise.generateNoiseMap(width, height, settings.noiseSettings, sampleCentre);
        AnimationCurve heightCurve_threadSafe = new AnimationCurve(settings.heightCurve.keys);
        float minValue = float.MaxValue;
        float maxValue = float.MinValue;

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                float minDist = float.MaxValue;
                Vector2 position = new Vector2(i, j) + (sampleCentre - Vector2.one * 85);
                foreach (var point in biomePoints)
                {
                    float distance = Vector2.Distance(position, new Vector2(point.x, point.y));
                    if (distance < minDist)
                    {
                        minDist = distance;
                        values[i, j] = point.biome.heightModification;
                        //curve = new AnimationCurve(point.biome.curve.keys);
                    }
                }
                if (i == 0 && j == 0)
                {
                    Debug.Log(position);
                }


                values[i, j] *= heightCurve_threadSafe.Evaluate(values[i, j]) * settings.heightMultiplier;
                if (values[i, j] > maxValue)
                {
                    maxValue = values[i, j];
                }
                if (values[i, j] < minValue)
                {
                    minValue = values[i, j];
                }
            }
        }
        return new HeightMap(values, minValue, maxValue);
    }
}

public class HeightMap
{
    public readonly float[,] values;
    public readonly float minValue;
    public readonly float maxValue;

    public HeightMap(float[,] values, float minValue, float maxValue)
    {
        this.values = values;
        this.minValue = minValue;
        this.maxValue = maxValue;
    }
}
