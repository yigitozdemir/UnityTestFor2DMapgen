using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class YMapRenderer : MonoBehaviour
{

    /// <summary>
    /// YTerrain object for data generation
    /// </summary>
    private YTerrain yTerrain;
    /// <summary>
    /// Base Tilemap to render map
    /// </summary>
    public GameObject baseTilemapGameObject;
    private Tilemap groundTilemap;

    public List<TileLimitDTO> tileLimits;

    public UnityEvent renderCompleted;
    void Start()
    {
        yTerrain = GetComponent<YTerrain>();
        Assert.IsNotNull(yTerrain, "yTerraing can not be null");
        Assert.IsNotNull(baseTilemapGameObject, "Base tilemap can not be null");

        groundTilemap = baseTilemapGameObject.GetComponent<Tilemap>();
        renderMap();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void renderMap()
    {
        for (int i = 0; i < yTerrain.width; i++)
        {
            for (int j = 0; j < yTerrain.height; j++)
            {
                groundTilemap.SetTile(new Vector3Int(i, j, 0), getTile(yTerrain.mapData[i, j]));
            }
        }
        renderCompleted.Invoke();
    }

    public TileBase getTile(float tileValue)
    {
        foreach (TileLimitDTO limitDTO in tileLimits)
        {
            if (limitDTO.min <= tileValue && limitDTO.max > tileValue)
            {
                return limitDTO.tile;
            }
        }

        Debug.Log("Tile not found for value" + tileValue);
        return null;
    }
}
