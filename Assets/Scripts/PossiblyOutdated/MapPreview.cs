using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MapPreview : MonoBehaviour
{
    public Renderer textureRender;
    public MeshFilter meshFilter;
    public MeshRenderer meshRenderer;



    public enum DrawMode { noiseMap, mesh, falloffMap };
    public DrawMode drawMode;

    public MeshSettings meshSettings;
    public HeightMapSettings heightMapSettings;
    public TextureData textureData;

    public Material terrainMaterial;



    [Range(0, MeshSettings.numberOfSupportedLOD - 1)]
    public int editorPreviewLOD;
    public bool autoUpdate;

    public void drawTexture(Texture2D texture)
    {
        
        textureRender.sharedMaterial.mainTexture = texture;
        textureRender.transform.localScale = new Vector3(texture.width, 1, texture.height) / 10;

        textureRender.gameObject.SetActive(true);
        meshFilter.gameObject.SetActive(false); 
    }
    public void drawMesh(MeshData meshData)
    {
        meshFilter.sharedMesh = meshData.createMesh();
        textureRender.gameObject.SetActive(false);
        meshFilter.gameObject.SetActive(true);
    }
   


    public void drawMapInEditor()
    {
        textureData.ApplyToMaterial(terrainMaterial);
        textureData.updateMeshHeights(terrainMaterial, heightMapSettings.minHeight, heightMapSettings.maxHeight);
        HeightMap heightMap = HeightMapGenerator.generateHeightMap(meshSettings.numVertPerLine, meshSettings.numVertPerLine, heightMapSettings, Vector2.zero);
        if (drawMode == DrawMode.noiseMap)
        {
            drawTexture(TextureGenerator.textureFromHeightMap(heightMap));
        }
        else if (drawMode == DrawMode.mesh)
        {
            drawMesh(MeshGenerator.generateTerrainMesh(heightMap.values, meshSettings, editorPreviewLOD));
        }
        else if (drawMode == DrawMode.falloffMap)
        {
            drawTexture(TextureGenerator.textureFromHeightMap(new HeightMap(FalloffGenerator.GenerateFallOffMap(meshSettings.numVertPerLine),0,1)));
        }
    }


    private void OnValidate()
    {

        if (meshSettings != null)
        {
            meshSettings.onValuesUpdated -= onValuesUpdated;
            meshSettings.onValuesUpdated += onValuesUpdated;
        }

        if (heightMapSettings != null)
        {
            heightMapSettings.onValuesUpdated -= onValuesUpdated;
            heightMapSettings.onValuesUpdated += onValuesUpdated;
        }
        if (textureData != null)
        {
            textureData.onValuesUpdated -= onValuesUpdated;
            textureData.onValuesUpdated += onValuesUpdated;
        }
    }
    void onValuesUpdated()
    {
        textureData.ApplyToMaterial(terrainMaterial);
        if (!Application.isPlaying)
        {
            drawMapInEditor();
        }
    }

    void OnTextureValuesUpdated()
    {
        textureData.ApplyToMaterial(terrainMaterial);
    }
}
