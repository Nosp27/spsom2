using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class ProceduralAsteroids : MonoBehaviour
{
    [SerializeField] private GameObject[] prefabList;
    [SerializeField] [Range(0f, 100f)] private float noiseScaleSq = 1.3f;
    [SerializeField] [Range(0, 100)] private float mapCellScale = 1;
    [SerializeField] [Range(0f, 1f)] private float minBound = 0.2f;
    [SerializeField] [Range(0f, 1f)] private float maxBound = 0.3f;
    [SerializeField] private int mapISize = 30;
    [SerializeField] private int mapJSize = 30;
    private GameObject map;

    private float noiseScale => Mathf.Sqrt(noiseScaleSq);

    private float old_minBound = 0.2f;
    private float old_maxBound = 0.3f;
    private int old_mapISize = 30;
    private int old_mapJSize = 30;
    private float old_noiseScale = 1;
    private float old_mapCellScale = 1;

    private void Start()
    {
        TrackedChanges();
        GenerateMap();
    }

    private bool TrackedChanges()
    {
        bool changed = false;
        if (!Mathf.Approximately(minBound, old_minBound))
        {
            changed = true;
        }
        else if (!Mathf.Approximately(maxBound, old_maxBound))
        {
            changed = true;
        }
        else if (mapISize != old_mapISize)
        {
            changed = true;
        }
        else if (mapJSize != old_mapJSize)
        {
            changed = true;
        }
        else if (!Mathf.Approximately(noiseScale, old_noiseScale))
        {
            changed = true;
        }
        else if (!Mathf.Approximately(mapCellScale, old_mapCellScale))
        {
            changed = true;
        }

        old_minBound = minBound;
        old_maxBound = maxBound;
        old_mapISize = mapISize;
        old_mapJSize = mapJSize;
        old_noiseScale = noiseScale;
        old_mapCellScale = mapCellScale;
        return changed;
    }

    private void Update()
    {
        if (TrackedChanges() || Keyboard.current.mKey.wasPressedThisFrame)
        {
            GenerateMap();
        }
    }

    
    [ContextMenu("Generate")]
    public void GenerateMap()
    {
        if (map)
            DestroyImmediate(map);

        if (mapISize == 0 || mapJSize == 0 || !Mathf.Approximately(maxBound, Mathf.Clamp01(maxBound)) ||
            !Mathf.Approximately(minBound, Mathf.Clamp01(minBound)))
        {
            return;
        }

        map = new GameObject("map");
        map.transform.parent = transform;
        map.transform.localPosition = Vector3.zero;

        for (int i = 0; i < mapISize; i++)
        {
            for (int j = 0; j < mapJSize; j++)
            {
                var value = Mathf.PerlinNoise(i * noiseScale, j * noiseScale);
                if (value > minBound && value < maxBound)
                {
                    GenerateNode(i, j);
                }
            }
        }
    }

    public void GenerateNode(int i, int j)
    {
        int prefabIdx = Random.Range(0, prefabList.Length);
        var prefab = prefabList[prefabIdx];
        GameObject go = Instantiate(prefab, map.transform);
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