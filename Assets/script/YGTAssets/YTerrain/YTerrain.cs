using System.Data.Common;
using System.Text;
using Unity.Collections;
using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.Events;

public class YTerrain : MonoBehaviour
{
    public int width;
    public int height;

    public float[,] mapData;

    public float randomSeed;


    private SpriteRenderer spriteRenderer;
    private Texture2D texture;

    public UnityEvent creationCompleted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (width == 0 || height == 0)
        {
            throw new System.Exception("YTerrain, width or height can not be zero");
        }
        //create map data
        initiateMap();
        


        //renderMap();
    }

    private void renderMap()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        texture = new Texture2D(width, height);
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                texture.SetPixel(i, j, new Color(mapData[i, j], mapData[i, j], mapData[i, j]));
            }
        }
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0, 0), 1.0f);
        spriteRenderer.sprite = sprite;
        //spriteRenderer.material.mainTexture = texture;
        texture.Apply();

        creationCompleted.Invoke();
    }


    /// <summary>
    /// Initiate a 2d map with perlin noise 
    /// </summary>
    public void initiateMap()
    {
        randomSeed = Random.Range(0f, 0.03f);
        float baseRnd = Random.Range(0.5f, 1.0f);
        mapData = new float[width, height];
        float x, y;

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                x = (float)i / (float)width;
                y = (float)j / (float)height;
                //Debug.Log("X: " + x +", Y: " + y);
                //mapData[i, j] = Mathf.PerlinNoise(x + i + randomSeed, y + j + randomSeed);
                mapData[i, j] = Mathf.PerlinNoise(x * randomSeed * i + baseRnd, y * randomSeed * j + baseRnd);
            }
        }

        Debug.Log(dumpMapData());
        //render tilemap
        creationCompleted.Invoke();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private string dumpMapData()
    {
        string result = "";
        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                sb.Append(mapData[i, j] + ",");
            }
            sb.AppendLine();
        }

        result = sb.ToString();
        return result;
    }
}
