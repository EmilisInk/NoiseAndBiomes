using UnityEngine;
using UnityEngine.Tilemaps;
using Unity.Mathematics;
using Random = UnityEngine.Random;

public class Generator : MonoBehaviour
{
    [Header("World Settings")]
    public int worldWidth = 100;
    public int worldHeight = 100;

    [Header("Noise Settings")]
    public float landScale = 0.05f;
    public float temperatureScale = 0.05f;
    public float humidityScale = 0.05f;

    [Header("Tilemap Settings")]
    public Tilemap tilemap;

    public TileBase waterTile;

    public TileBase polarDesertTile;
    public TileBase tundraTile;
    public TileBase taigaTile;
    public TileBase steppeTile;
    public TileBase temperateForestTile;
    public TileBase temperateRainForestTile;
    public TileBase desertTile;
    public TileBase savannaTile;
    public TileBase tropicalRainforestTile;

    public int seed = 0;

    void Start()
    {
        GenerateWorld();
    }

    void GenerateWorld()
    {
        var offset = new float2(seed, seed);


        for (int x = 0; x < worldWidth; x++)
        {
            for (int y = 0; y < worldHeight; y++)
            {
                float land = noise.snoise(new float2(x * landScale + offset.x, y * landScale + offset.y));

                float temp = noise.snoise(new float2(x * temperatureScale + offset.x + 100, y * temperatureScale + offset.y + 100));

                float humid = noise.snoise(new float2(x * humidityScale + offset.x + 200, y * humidityScale + offset.y + 200));

                var pos = new Vector3Int(x, y, 0);

                if (land < -0.1f)
                {
                    tilemap.SetTile(pos, waterTile);
                    continue;
                }

                if (temp < -0.3f && humid < -0.2f)
                {
                    tilemap.SetTile(pos, polarDesertTile);
                }
                else if (temp < -0.3f && humid >= -0.2f && humid <= 0.2f)
                {
                    tilemap.SetTile(pos, tundraTile);
                }
                else if (temp < -0.3f && humid > 0.2f)
                {
                    tilemap.SetTile(pos, taigaTile);
                }
                else if (temp >= -0.3f && temp <= 0.3f && humid < -0.2f)
                {
                    tilemap.SetTile(pos, steppeTile);
                }
                else if (temp >= -0.3f && temp <= 0.3f && humid >= -0.2f && humid <= 0.2f)
                {
                    tilemap.SetTile(pos, temperateForestTile);
                }
                else if (temp >= -0.3f && temp <= 0.3f && humid > 0.2f)
                {
                    tilemap.SetTile(pos, temperateRainForestTile);
                }
                else if (temp > 0.3f && humid < -0.2f)
                {
                    tilemap.SetTile(pos, desertTile);
                }
                else if (temp > 0.3f && humid >= -0.2f && humid <= 0.2f)
                {
                    tilemap.SetTile(pos, savannaTile);
                }
                else if (temp > 0.3f && humid > 0.2f)
                {
                    tilemap.SetTile(pos, tropicalRainforestTile);
                }
            }
        }
    }
}
