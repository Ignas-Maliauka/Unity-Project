using System;
using UnityEngine;

public static class BiomeNoise 
{
    private static float biomePatternRandomness = 10f;
    public static BiomePoints[] generateBiomeNoise(int chunkSize, int biomeAmount, Biome[] biomes)
    {
        BiomePoints[] result = new BiomePoints[biomeAmount];
        Vector2[] biomePoints = generateRandomBiomePattern(chunkSize, biomeAmount);
        for (int i = 0; i < biomeAmount; i++)
        {
            result[i] = assignRandomBiome(biomePoints[i], biomes);
        }
        return result;
    }
    private static Vector2[] generateRandomBiomePattern(int chunkSize, int biomeAmount)
    {
        float step = chunkSize / biomeAmount;

        Vector2[] results = new Vector2[biomeAmount];
        for (int i = 1; i <= biomeAmount; i++)
        {
            float randomOffset = UnityEngine.Random.Range(-biomePatternRandomness, biomePatternRandomness);
            float value = i * step + randomOffset;
            results[i - 1].x = value - chunkSize / 2;
        }
        for (int i = 0; i < results.Length; i++)
        {
            int j = UnityEngine.Random.Range(i, results.Length);
            float temp = results[i].x;
            results[i].x = results[j].x;
            results[j].x = temp;
        }
        for (int i = 1; i <= biomeAmount; i++)
        {
            float randomOffset = UnityEngine.Random.Range(-biomePatternRandomness, biomePatternRandomness);
            float value = i * step + randomOffset;
            results[i - 1].y = value - chunkSize / 2;
        }
        for (int i = 0; i < results.Length; i++)
        {
            int j = UnityEngine.Random.Range(i, results.Length);
            float temp = results[i].y;
            results[i].y = results[j].y;
            results[j].y = temp;
        }
        return results;
    }
    private static BiomePoints assignRandomBiome(Vector2 biomePoints, Biome[] biomes)
    {
        float total = 0;
        BiomePoints result = new BiomePoints();
        result.x = biomePoints.x;
        result.y = biomePoints.y;
        foreach (Biome biome in biomes)
        {
            total += biome.spawningWeight;
        }
        float r = UnityEngine.Random.Range(0f, total);
        float cumulative = 0f;
        for (int i = 0; i < biomes.Length; i++)
        {
            cumulative += biomes[i].spawningWeight;
            if (r <= cumulative)
            {
                
                result.biome = biomes[i];
                return result;
            }
                 
        }
        result.biome = biomes[0];
        return result;
    }
}
//1) Separate your world into a grid of chunks (e.g. 64 by 64 tiles).
//2) For each chunk, select a random point (e.g. x=14, y = 54) and decide on a biome. We'll call this a "biome point."
//Need to also have logic, so that very different biomes could not be close? (aka ice near fire)
//3) for each pixel/tile/block in your world, calculate the distance to the nearest "biome point." This tile will become the biome of its closest biome point.
[Serializable]
public struct BiomePoints
{
    public float x;
    public float y;
    public Biome biome;
}
