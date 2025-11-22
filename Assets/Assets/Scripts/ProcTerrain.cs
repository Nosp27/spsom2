using UnityEngine;
using System.Collections;

public class ProcTerrain : MonoBehaviour
{
    [Header("Terrain Generation Settings")]
    [SerializeField] private int terrainSize = 512;
    [SerializeField] private float terrainHeight = 100f;
    [SerializeField] private float noiseScale = 50f;
    [SerializeField] private int seed = 0;
    
    [Header("Mountain Settings")]
    [SerializeField] private int mountainOctaves = 8;
    [SerializeField] private float mountainPersistance = 0.5f;
    [SerializeField] private float mountainLacunarity = 2f;
    [SerializeField] private Vector2 mountainOffset;
    [SerializeField] private AnimationCurve mountainHeightCurve;
    
    [Header("Crater Settings")]
    [SerializeField] private int maxCraters = 200;
    [SerializeField] private float minCraterSize = 5f;
    [SerializeField] private float maxCraterSize = 50f;
    [SerializeField] private float craterDepth = 0.3f;
    [SerializeField] private float craterRimHeight = 0.1f;
    [SerializeField] private AnimationCurve craterProfileCurve;
    
    [Header("Advanced Noise Settings")]
    [SerializeField] private float ridgeNoiseScale = 100f;
    [SerializeField] private float ridgeNoiseWeight = 0.3f;
    [SerializeField] private float warpingStrength = 0.5f;
    
    [Header("Rendering Settings")]
    [SerializeField] private Material moonMaterial;
    [SerializeField] private bool generateCollider = true;
    [SerializeField] private LODGroup lodGroup;
    
    private TerrainData terrainData;
    private Terrain terrain;
    private float[,] heightMap;
    
    // For async generation
    private bool isGenerating = false;
    private Coroutine generationCoroutine;
    
    void Start()
    {
        GenerateTerrain();
    }
    
    [ContextMenu("Generate Moon Terrain")]
    public void GenerateTerrain()
    {
        if (isGenerating) return;
        
        generationCoroutine = StartCoroutine(GenerateTerrainAsync());
    }
    
    private IEnumerator GenerateTerrainAsync()
    {
        isGenerating = true;
        
        // Initialize random seed
        Random.InitState(seed == 0 ? Random.Range(1, 99999) : seed);
        
        // Create heightmap
        heightMap = new float[terrainSize, terrainSize];
        
        // Step 1: Generate base mountains with multi-octave noise
        yield return StartCoroutine(GenerateMountainNoise());
        
        // Step 2: Add ridge noise for mountain ranges
        yield return StartCoroutine(AddRidgeNoise());
        
        // Step 3: Apply domain warping for more natural formations
        yield return StartCoroutine(ApplyDomainWarping());
        
        // Step 4: Add craters
        yield return StartCoroutine(AddCraters());
        
        // Step 5: Normalize and apply height curve
        yield return StartCoroutine(NormalizeHeightmap());
        
        // Step 6: Create and apply terrain
        yield return StartCoroutine(CreateTerrain());
        
        isGenerating = false;
    }
    
    private IEnumerator GenerateMountainNoise()
    {
        Vector2[] octaveOffsets = new Vector2[mountainOctaves];
        
        // Generate random offsets for each octave
        for (int i = 0; i < mountainOctaves; i++)
        {
            float offsetX = Random.Range(-10000f, 10000f) + mountainOffset.x;
            float offsetY = Random.Range(-10000f, 10000f) + mountainOffset.y;
            octaveOffsets[i] = new Vector2(offsetX, offsetY);
        }
        
        float maxNoiseHeight = float.MinValue;
        float minNoiseHeight = float.MaxValue;
        
        // Generate noise map
        for (int y = 0; y < terrainSize; y++)
        {
            for (int x = 0; x < terrainSize; x++)
            {
                float amplitude = 1f;
                float frequency = 1f;
                float noiseHeight = 0f;
                
                for (int i = 0; i < mountainOctaves; i++)
                {
                    float sampleX = (x - terrainSize / 2f) / noiseScale * frequency + octaveOffsets[i].x;
                    float sampleY = (y - terrainSize / 2f) / noiseScale * frequency + octaveOffsets[i].y;
                    
                    float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2f - 1f;
                    noiseHeight += perlinValue * amplitude;
                    
                    amplitude *= mountainPersistance;
                    frequency *= mountainLacunarity;
                }
                
                // Update min/max for normalization
                if (noiseHeight > maxNoiseHeight) maxNoiseHeight = noiseHeight;
                if (noiseHeight < minNoiseHeight) minNoiseHeight = noiseHeight;
                
                heightMap[x, y] = noiseHeight;
            }
            
            // Yield every row to prevent freezing
            if (y % 32 == 0) yield return null;
        }
        
        // Normalize this pass
        for (int y = 0; y < terrainSize; y++)
        {
            for (int x = 0; x < terrainSize; x++)
            {
                heightMap[x, y] = Mathf.InverseLerp(minNoiseHeight, maxNoiseHeight, heightMap[x, y]);
            }
        }
        
        yield return null;
    }
    
    private IEnumerator AddRidgeNoise()
    {
        Vector2 ridgeOffset = new Vector2(
            Random.Range(-10000f, 10000f),
            Random.Range(-10000f, 10000f)
        );
        
        for (int y = 0; y < terrainSize; y++)
        {
            for (int x = 0; x < terrainSize; x++)
            {
                float sampleX = (x - terrainSize / 2f) / ridgeNoiseScale + ridgeOffset.x;
                float sampleY = (y - terrainSize / 2f) / ridgeNoiseScale + ridgeOffset.y;
                
                // Ridge noise formula: 1 - |Perlin| * 2
                float ridgeValue = 1f - Mathf.Abs(Mathf.PerlinNoise(sampleX, sampleY) * 2f - 1f);
                ridgeValue = Mathf.Pow(ridgeValue, 2f); // Sharpen ridges
                
                heightMap[x, y] = Mathf.Lerp(heightMap[x, y], ridgeValue, ridgeNoiseWeight);
            }
            
            if (y % 32 == 0) yield return null;
        }
    }
    
    private IEnumerator ApplyDomainWarping()
    {
        Vector2 warpOffset1 = new Vector2(Random.Range(-10000f, 10000f), Random.Range(-10000f, 10000f));
        Vector2 warpOffset2 = new Vector2(Random.Range(-10000f, 10000f), Random.Range(-10000f, 10000f));
        
        float[,] warpedHeightMap = new float[terrainSize, terrainSize];
        
        for (int y = 0; y < terrainSize; y++)
        {
            for (int x = 0; x < terrainSize; x++)
            {
                // First warp sample
                float warpX1 = (x + (Mathf.PerlinNoise(x * 0.01f + warpOffset1.x, y * 0.01f + warpOffset1.y) * 2f - 1f) * warpingStrength);
                float warpY1 = (y + (Mathf.PerlinNoise(x * 0.01f + warpOffset2.x, y * 0.01f + warpOffset2.y) * 2f - 1f) * warpingStrength);
                
                // Second warp sample for more complexity
                float warpX2 = (warpX1 + (Mathf.PerlinNoise(warpX1 * 0.02f, warpY1 * 0.02f) * 2f - 1f) * warpingStrength * 0.5f);
                float warpY2 = (warpY1 + (Mathf.PerlinNoise(warpX1 * 0.02f, warpY1 * 0.02f) * 2f - 1f) * warpingStrength * 0.5f);
                
                // Sample original heightmap with warped coordinates
                int sampleX = Mathf.Clamp(Mathf.RoundToInt(warpX2), 0, terrainSize - 1);
                int sampleY = Mathf.Clamp(Mathf.RoundToInt(warpY2), 0, terrainSize - 1);
                
                warpedHeightMap[x, y] = heightMap[sampleX, sampleY];
            }
            
            if (y % 32 == 0) yield return null;
        }
        
        heightMap = warpedHeightMap;
    }
    
    private IEnumerator AddCraters()
    {
        int craterCount = Random.Range(maxCraters / 2, maxCraters);
        
        for (int i = 0; i < craterCount; i++)
        {
            // Random crater position
            float craterX = Random.Range(0, terrainSize);
            float craterY = Random.Range(0, terrainSize);
            float radius = Random.Range(minCraterSize, maxCraterSize);
            
            AddCrater(craterX, craterY, radius);
            
            // Yield every few craters
            if (i % 10 == 0) yield return null;
        }
    }
    
    private void AddCrater(float centerX, float centerY, float radius)
    {
        int startX = Mathf.Max(0, Mathf.FloorToInt(centerX - radius));
        int endX = Mathf.Min(terrainSize - 1, Mathf.CeilToInt(centerX + radius));
        int startY = Mathf.Max(0, Mathf.FloorToInt(centerY - radius));
        int endY = Mathf.Min(terrainSize - 1, Mathf.CeilToInt(centerY + radius));
        
        float radiusSquared = radius * radius;
        float rimWidth = radius * 0.2f;
        
        for (int y = startY; y <= endY; y++)
        {
            for (int x = startX; x <= endX; x++)
            {
                float dx = x - centerX;
                float dy = y - centerY;
                float distanceSquared = dx * dx + dy * dy;
                
                if (distanceSquared <= radiusSquared)
                {
                    float distance = Mathf.Sqrt(distanceSquared);
                    float normalizedDistance = distance / radius;
                    
                    // Crater profile: rim around edge, depression in center
                    float craterEffect = 0f;
                    
                    if (normalizedDistance > 0.8f)
                    {
                        // Rim - raised area
                        float rimFactor = (normalizedDistance - 0.8f) / 0.2f;
                        craterEffect = craterRimHeight * craterProfileCurve.Evaluate(rimFactor);
                    }
                    else
                    {
                        // Depression
                        craterEffect = -craterDepth * craterProfileCurve.Evaluate(normalizedDistance / 0.8f);
                    }
                    
                    // Blend crater effect with existing height
                    heightMap[x, y] = Mathf.Clamp01(heightMap[x, y] + craterEffect);
                }
            }
        }
    }
    
    private IEnumerator NormalizeHeightmap()
    {
        // Apply mountain height curve
        for (int y = 0; y < terrainSize; y++)
        {
            for (int x = 0; x < terrainSize; x++)
            {
                heightMap[x, y] = mountainHeightCurve.Evaluate(heightMap[x, y]);
            }
            
            if (y % 64 == 0) yield return null;
        }
    }
    
    private IEnumerator CreateTerrain()
    {
        // Check if we need to cleanup old terrain
        Terrain existingTerrain = GetComponent<Terrain>();
        if (existingTerrain != null)
        {
            DestroyImmediate(existingTerrain.terrainData);
            DestroyImmediate(existingTerrain);
        }
        
        // Create terrain data
        terrainData = new TerrainData();
        terrainData.heightmapResolution = terrainSize;
        terrainData.size = new Vector3(terrainSize, terrainHeight, terrainSize);
        
        // Apply heightmap
        terrainData.SetHeights(0, 0, heightMap);
        
        // Configure terrain
        terrainData.baseMapResolution = 1024;
        terrainData.SetDetailResolution(1024, 32);
        
        // Create terrain component
        terrain = gameObject.AddComponent<Terrain>();
        terrain.terrainData = terrainData;
        terrain.materialTemplate = moonMaterial;
        
        // Add collider if requested
        if (generateCollider)
        {
            TerrainCollider terrainCollider = gameObject.AddComponent<TerrainCollider>();
            terrainCollider.terrainData = terrainData;
        }
        
        // Setup LOD if requested
        if (lodGroup != null)
        {
            SetupLOD();
        }
        
        Debug.Log($"Moon terrain generated with {terrainSize}x{terrainSize} resolution and height {terrainHeight}");
        yield return null;
    }
    
    private void SetupLOD()
    {
        LOD[] lods = new LOD[1];
        
        Renderer[] renderers = new Renderer[] { terrain.GetComponent<Renderer>() };
        lods[0] = new LOD(0.1f, renderers);
        
        lodGroup.SetLODs(lods);
        lodGroup.RecalculateBounds();
    }
    
    [ContextMenu("Randomize Seed and Regenerate")]
    public void RandomizeAndGenerate()
    {
        seed = Random.Range(1, 99999);
        GenerateTerrain();
    }
    
    [ContextMenu("Export Heightmap as PNG")]
    public void ExportHeightmap()
    {
        if (heightMap == null) return;
        
        Texture2D heightmapTexture = new Texture2D(terrainSize, terrainSize);
        
        for (int y = 0; y < terrainSize; y++)
        {
            for (int x = 0; x < terrainSize; x++)
            {
                float height = heightMap[x, y];
                heightmapTexture.SetPixel(x, y, new Color(height, height, height));
            }
        }
        
        heightmapTexture.Apply();
        
        byte[] pngData = heightmapTexture.EncodeToPNG();
        System.IO.File.WriteAllBytes(Application.dataPath + "/MoonHeightmap_" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + ".png", pngData);
        
        Debug.Log("Heightmap exported to: " + Application.dataPath);
    }
    
    void OnDestroy()
    {
        if (isGenerating && generationCoroutine != null)
        {
            StopCoroutine(generationCoroutine);
        }
    }
    
    // Gizmos for visualization in editor
    void OnDrawGizmosSelected()
    {
        if (heightMap != null && terrain != null)
        {
            Gizmos.color = Color.gray;
            Gizmos.DrawWireCube(transform.position + Vector3.up * terrainHeight * 0.5f, 
                               new Vector3(terrainSize, terrainHeight, terrainSize));
        }
    }
}