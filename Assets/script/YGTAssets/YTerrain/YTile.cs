using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Tiles/YTile")]
public class YTile : Tile
{
    [Header("Gameplay Metadata")]
    public bool walkable = true;
    public int movementCost = 1;
    public string biomeId = "grass";
    public float spawnWeight = 0f;

    public TerrainType terrainType;
}