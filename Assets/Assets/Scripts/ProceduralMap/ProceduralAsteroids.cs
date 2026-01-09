using UnityEngine;
using Random = UnityEngine.Random;

[ExecuteInEditMode]
public class ProceduralAsteroids : MonoBehaviour
{
    [SerializeField] private GameObject[] prefabList;
    [SerializeField] [Range(0f, 100f)] private float noiseScaleSq = 1.3f;
    [SerializeField] [Range(0, 100)] private float mapCellScale = 1;
    [SerializeField] [Range(0f, 1f)] private float minBound = 0.2f;
    [SerializeField] [Range(0f, 1f)] private float gap = 0.1f;
    [SerializeField] private int mapISize = 30;
    [SerializeField] private int mapJSize = 30;

    private bool changed;

    private float sqrtNoiseScale => Mathf.Sqrt(noiseScaleSq);
    private float maxBound => minBound + gap;

    private void OnValidate()
    {
        changed = true;
    }

    private void Update()
    {
        if (!changed)
            return;
        GenerateMap();
        changed = false;
    }

    
    [ContextMenu("Generate")]
    public void GenerateMap()
    {
        if (transform.childCount > 1)
        {
            Debug.LogWarning("Procedural asteroinds has more than one child!");
            return;
        }

        if (transform.childCount == 1)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }

        if (mapISize == 0 || mapJSize == 0 || !Mathf.Approximately(maxBound, Mathf.Clamp01(maxBound)) ||
            !Mathf.Approximately(minBound, Mathf.Clamp01(minBound)))
        {
            return;
        }

        var map = transform.childCount > 0 ? transform.GetChild(0) : new GameObject("map").transform;
        map.transform.parent = transform;
        map.transform.localPosition = Vector3.zero;

        for (int i = 0; i < mapISize; i++)
        {
            for (int j = 0; j < mapJSize; j++)
            {
                var value = Mathf.PerlinNoise(i * sqrtNoiseScale, j * sqrtNoiseScale);
                if (value > minBound && value < maxBound)
                {
                    GenerateNode(i, j, map.transform);
                }
            }
        }
    }

    public void GenerateNode(int i, int j, Transform parent)
    {
        int prefabIdx = Random.Range(0, prefabList.Length);
        var prefab = prefabList[prefabIdx];
        GameObject go = Instantiate(prefab, parent);
        go.transform.localPosition = CellPosition(i, j);
        go.transform.rotation = Random.rotation;
        go.name = $"node_{i}_{j}";
    }

    private Vector3 CellPosition(int i, int j)
    {
        Vector3 startPoint = new Vector3(-mapCellScale * mapISize / 2, 0, -mapCellScale * mapJSize / 2);
        return startPoint + new Vector3(i * mapCellScale, 0, j * mapCellScale);
    }

    // private void OnDrawGizmosSelected()
    // {
    //     for (int i = 0; i < mapISize; i++)
    //     {
    //         for (int j = 0; j < mapJSize; j++)
    //         {
    //             var value = Mathf.PerlinNoise(i * noiseScale, j * noiseScale);
    //             if (value > minBound && value < maxBound)
    //             {
    //                 Gizmos.color = Color.green;
    //             }
    //             else
    //             {
    //                 Gizmos.color = Color.red;
    //             }
    //
    //             Gizmos.DrawWireSphere(
    //                 new Vector3(i * mapCellScale, value * 10, j * mapCellScale), mapCellScale * 0.7f
    //             );
    //         }
    //     }
    // }
}