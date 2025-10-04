using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CityPositioner : MonoBehaviour
{
    /// <summary>
    /// How many cities will be spawned initially
    /// </summary>
    public int initialCityCount = 2;

    /// <summary>
    /// Game object that contains base tile map
    /// </summary>
    public GameObject baseTilemapGameObject;

    private Tilemap baseTilemap;

    /// <summary>
    /// List of terrain types which is forbidden to build a city
    /// </summary>
    private TerrainType[] DISALLOWED_TERRAIN_TYPES = { TerrainType.Water };
    void Start()
    {
        baseTilemap = baseTilemapGameObject.GetComponent<Tilemap>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void locateCities()
    {
        int currentCityCount = 0;

        while (currentCityCount < initialCityCount)
        {
            locateCity();
            currentCityCount++;
        }
    }

    public void locateCity()
    {
        bool cityLocated = false;

        while (!cityLocated)
        {
            //Debug.Log(baseTilemap.cellBounds);
            int x = Random.Range(0, baseTilemap.cellBounds.size.x);
            int y = Random.Range(0, baseTilemap.cellBounds.size.y);
            TerrainType terrainType = getTerrainType(x, y);

            if (!DISALLOWED_TERRAIN_TYPES.Contains(terrainType))
            {
                Debug.Log("x: " + x + " y: " + y + "terrain type: " + terrainType);
                cityLocated = true;
            }
        }

    }

    private TerrainType getTerrainType(int x, int y)
    {
        return baseTilemap.GetTile<YTile>(new Vector3Int(x, y, 0)).terrainType;
    }
}
