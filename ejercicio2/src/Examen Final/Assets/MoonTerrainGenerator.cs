using UnityEngine;

[RequireComponent(typeof(Terrain))]
public class MoonTerrainGenerator : MonoBehaviour
{
    [Header("Terreno")]
    public int terrainSize = 500;
    public int heightmapResolution = 513;

    [Header("Ruido base")]
    public float noiseScale = 0.02f;
    public float noiseStrength = 0.01f;

    [Header("Cráteres")]
    public int craterCount = 150;
    public int minCraterRadius = 2;
    public int maxCraterRadius = 25;
    public float minDepth = 0.005f;
    public float maxDepth = 0.03f;
    public float rimHeight = 0.005f;

    private Terrain terrain;
    private TerrainData terrainData;

    private void Start()
    {
        terrain = GetComponent<Terrain>();
        terrainData = terrain.terrainData;

        ConfigureTerrain();
        GenerateMoonSurface();
    }

    private void ConfigureTerrain()
    {
        terrainData.heightmapResolution = heightmapResolution;
        terrainData.size = new Vector3(
            terrainSize,
            100,
            terrainSize
        );
    }

    private void GenerateMoonSurface()
    {
        int resolution = terrainData.heightmapResolution;

        float[,] heights = new float[
            resolution,
            resolution
        ];

        GenerateBaseNoise(heights, resolution);

        for (int i = 0; i < craterCount; i++)
        {
            CreateCrater(
                heights,
                resolution
            );
        }

        terrainData.SetHeights(
            0,
            0,
            heights
        );
    }

    private void GenerateBaseNoise(
        float[,] heights,
        int resolution
    )
    {
        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float nx = x * noiseScale;
                float ny = y * noiseScale;

                heights[y, x] =
                    Mathf.PerlinNoise(nx, ny)
                    * noiseStrength;
            }
        }
    }

    private void CreateCrater(
        float[,] heights,
        int resolution
    )
    {
        int centerX = Random.Range(
            maxCraterRadius,
            resolution - maxCraterRadius
        );

        int centerY = Random.Range(
            maxCraterRadius,
            resolution - maxCraterRadius
        );

        int radius = Random.Range(
            minCraterRadius,
            maxCraterRadius
        );

        float depth = Random.Range(
            minDepth,
            maxDepth
        );

        int outerRadius = Mathf.RoundToInt(
            radius * 1.25f
        );

        for (int y = centerY - outerRadius;
             y <= centerY + outerRadius;
             y++)
        {
            for (int x = centerX - outerRadius;
                 x <= centerX + outerRadius;
                 x++)
            {
                if (
                    x < 0 ||
                    x >= resolution ||
                    y < 0 ||
                    y >= resolution
                )
                {
                    continue;
                }

                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    new Vector2(centerX, centerY)
                );

                if (distance < radius)
                {
                    float t = distance / radius;

                    float depression =
                        Mathf.Cos(
                            t * Mathf.PI * 0.5f
                        );

                    heights[y, x] -=
                        depression * depth;
                }
                else if (distance < outerRadius)
                {
                    float t =
                        (distance - radius)
                        /
                        (outerRadius - radius);

                    float rim =
                        Mathf.Cos(
                            t * Mathf.PI * 0.5f
                        );

                    heights[y, x] +=
                        rim * rimHeight;
                }
            }
        }
    }
}