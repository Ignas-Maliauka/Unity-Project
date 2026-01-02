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
        float minValue = float.MaxValue;
        float maxValue = float.MinValue;

        float halfWidth = width / 2f;
        float halfHeight = height / 2f;

        // Precompute thread-safe animation curves and data for biomes (if any)
        AnimationCurve[] biomeCurves = null;
        Vector2[] biomePositions = null;
        if (biomePoints != null && biomePoints.Length > 0)
        {
            int bCount = biomePoints.Length;
            biomeCurves = new AnimationCurve[bCount];
            biomePositions = new Vector2[bCount];
            for (int b = 0; b < bCount; b++)
            {
                biomeCurves[b] = new AnimationCurve(biomePoints[b].biome.curve.keys);
                biomePositions[b] = new Vector2(biomePoints[b].x, biomePoints[b].y);
            }
        }

        // Tunable: distance within which other biomes blend with the closest biome
        const float blendDistance = 300; // adjust to taste (units are same as biomePositions/sampleCentre)
        const float eps = 0.000001f;

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                // compute the world-space/sample-space position consistent with Noise.generateNoiseMap
                Vector2 position = new Vector2(i, j) - new Vector2(halfWidth, halfHeight) + sampleCentre;

                float baseNoiseValue = values[i, j];

                float finalHeight = 1;

                    // find closest biome
                    int bCount = biomeCurves.Length;
                    float minDist = float.MaxValue;
                    int minIndex = 0;
                    float[] distances = new float[bCount];
                    for (int b = 0; b < bCount; b++)
                    {
                        float d = Vector2.Distance(position, biomePositions[b]);
                        distances[b] = d;
                        if (d < minDist)
                        {
                            minDist = d;
                            minIndex = b;
                        }
                    }

                    // collect biomes that should blend with the closest one (within blendDistance of the closest)
                    List<int> blendIndices = new List<int>();
                    for (int b = 0; b < bCount; b++)
                    {
                        if (distances[b] - minDist <= blendDistance)
                        {
                            blendIndices.Add(b);
                        }
                    }

                    if (blendIndices.Count == 1)
                    {
                        // Only the closest biome contributes -> use its curve
                        finalHeight = biomeCurves[minIndex].Evaluate(baseNoiseValue);
                    }
                    else
                    {
                        // Blend between closest and nearby biomes using linear falloff from minDist -> minDist+blendDistance
                        float totalWeight = 0f;
                        float[] weights = new float[blendIndices.Count];
                        for (int k = 0; k < blendIndices.Count; k++)
                        {
                            int b = blendIndices[k];
                            float d = distances[b];
                            // weight 1 at closest (d == minDist), down to 0 at minDist+blendDistance
                            float w = 1f - ((d - minDist) / (blendDistance + eps));
                            w = Mathf.Clamp01(w);
                            weights[k] = w;
                            totalWeight += w;
                        }

                        // normalized weighted sum of biome-evaluated heights
                        float blendedBiomeHeight = 0f;
                        if (totalWeight > eps)
                        {
                            for (int k = 0; k < blendIndices.Count; k++)
                            {
                                int b = blendIndices[k];
                                float normalizedWeight = weights[k] / totalWeight;
                                float biomeEval = biomeCurves[b].Evaluate(baseNoiseValue);
                                blendedBiomeHeight += biomeEval * normalizedWeight;
                            }
                        }
                        else
                        {
                            // fallback: use closest biome if numerical edge-case occurs
                            blendedBiomeHeight = biomeCurves[minIndex].Evaluate(baseNoiseValue);
                        }

                        finalHeight = blendedBiomeHeight;
                    }
                

                finalHeight *= settings.heightMultiplier;

                values[i, j] = finalHeight;

                minValue = Mathf.Min(minValue, values[i, j]);
                maxValue = Mathf.Max(maxValue, values[i, j]);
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
