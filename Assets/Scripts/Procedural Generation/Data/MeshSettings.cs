using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu()]
public class MeshSettings : ScriptableObject
{
    public const int numberOfSupportedLOD = 5;
    public const int numberOfSupportedChunkSizes = 9;
    public const int numberOfSupportedFlatshadedChunkSizes = 3;
    public static readonly int[] supportedChunkSizes = { 48, 72, 96, 120, 144, 168, 192, 216, 240 };

    public int amountOfChunksExcludingMiddle;

    public float meshScale = 2f;

    [Range(0, numberOfSupportedChunkSizes - 1)]
    public int chunkSizeIndex;


    // number of vertices per line of a mesh rendeder at the highest resoliution (LOD = 0). Includes 2 extra vertices that are excluded from final mesh, but used for calculating normals
    public int numVertPerLine
    {
        get
        {
            return supportedChunkSizes[chunkSizeIndex] + 5; 
        }
    }
    public float meshWorldSize
    {
        get
        {
            return (numVertPerLine - 3) * meshScale;
        }
    }
}
