using UnityEditor.TerrainTools;
using UnityEngine;

public static class BiomeNoise 
{
    private static float biomePatternRandomness = 10f;
    public static Vector2[] generateBiomeNoise(int chunkSize, int biomeAmount)
    {
        Vector2[] biomePoints = generateRandomBiomePattern(chunkSize, biomeAmount);

        return biomePoints;
    }
    private static Vector2[] generateRandomBiomePattern(int chunkSize, int biomeAmount)
    {
        float step = chunkSize / biomeAmount;

        Vector2[] results = new Vector2[biomeAmount];
        for (int i = 1; i <= biomeAmount; i++)
        {
            float randomOffset = Random.Range(-biomePatternRandomness, biomePatternRandomness);
            float value = i * step + randomOffset;
            results[i - 1].x = value;
        }
        for (int i = 0; i < results.Length; i++)
        {
            int j = Random.Range(i, results.Length);
            float temp = results[i].x;
            results[i].x = results[j].x;
            results[j].x = temp;
        }
        for (int i = 1; i <= biomeAmount; i++)
        {
            float randomOffset = Random.Range(-biomePatternRandomness, biomePatternRandomness);
            float value = i * step + randomOffset;
            results[i - 1].y = value;
        }
        for (int i = 0; i < results.Length; i++)
        {
            int j = Random.Range(i, results.Length);
            float temp = results[i].y;
            results[i].y = results[j].y;
            results[j].y = temp;
        }
        return results;
    }
}
//1) Separate your world into a grid of chunks (e.g. 64 by 64 tiles).
//2) For each chunk, select a random point (e.g. x=14, y = 54) and decide on a biome. We'll call this a "biome point."
//Need to also have logic, so that very different biomes could not be close? (aka ice near fire)
//3) for each pixel/tile/block in your world, calculate the distance to the nearest "biome point." This tile will become the biome of its closest biome point.