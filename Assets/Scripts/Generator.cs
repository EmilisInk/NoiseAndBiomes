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
                float landA = noise.snoise(new float2(x * landScale + offset.x, y * landScale + offset.y));
                float landB = noise.snoise(new float2(x * landScale * 2f + offset.x + 200, y * landScale * 2f + offset.y + 200));
                float land = (landA * 0.7f) + (landB * 0.3f);

                float latitude = (float)y / worldHeight;
                float latTemp = math.lerp(-1f, 1f, latitude);

                float tempNoise = noise.snoise(new float2(x * temperatureScale + offset.x + 80, y * temperatureScale + offset.y + 80));
                float temp = latTemp + tempNoise * 0.35f;

                float humidNoise = noise.snoise(new float2(x * humidityScale + offset.x + 160, y * humidityScale + offset.y + 160));
                float humid = humidNoise + (land > 0 ? 0.15f : 0f);

                var pos = new Vector3Int(x, y, 0);

                if (land < -0.1f)
                {
                    tilemap.SetTile(pos, waterTile);
                    continue;
                }

                // ===== BIOMES =====
                if (temp < -0.5f)
                {
                    if (humid < -0.2f)
                        tilemap.SetTile(pos, polarDesertTile);
                    else
                        tilemap.SetTile(pos, tundraTile);
                }
                else if (temp < -0.1f)
                {
                    if (humid < -0.3f)
                        tilemap.SetTile(pos, steppeTile);
                    else if (humid < 0.2f)
                        tilemap.SetTile(pos, taigaTile);
                    else
                        tilemap.SetTile(pos, temperateRainForestTile);
                }
                else if (temp < 0.4f)
                {
                    if (humid < -0.35f)
                        tilemap.SetTile(pos, desertTile);
                    else if (humid < 0.15f)
                        tilemap.SetTile(pos, savannaTile);
                    else
                        tilemap.SetTile(pos, temperateForestTile);
                }
                else
                {
                    if (humid < -0.25f)
                        tilemap.SetTile(pos, desertTile);
                    else if (humid < 0.25f)
                        tilemap.SetTile(pos, savannaTile);
                    else
                        tilemap.SetTile(pos, tropicalRainforestTile);
                }
            }
        }
    }
}