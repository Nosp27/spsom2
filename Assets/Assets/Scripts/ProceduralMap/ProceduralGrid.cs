using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;


[Serializable]
public struct GridEntry
{
    public string ResourcesPath;
    private GameObject loadedGO;
    public Vector3Int boundsOverride;

    public bool array;
    public Vector3Int arraySize;

    [FormerlySerializedAs("extraWeight")] public float weight;

    public GameObject GetGO()
    {
        if (ResourcesPath == "")
        {
            return null;
        }

        if (!loadedGO)
        {
            loadedGO = Resources.Load($"ProceduralGrid/{ResourcesPath}").GameObject();
        }

        return loadedGO;
    }
}


[ExecuteInEditMode]
public class ProceduralGrid : MonoBehaviour
{
    [SerializeField] private float scale = 1;
    [SerializeField] private GridEntry floor;
    [SerializeField] private GridEntry[] gridEntries;
    [SerializeField] private Vector3Int mapSize = new Vector3Int(30, 0, 30);

    private HashSet<Vector3Int> occupationMap = new HashSet<Vector3Int>();
    private Transform mapParent;
    [SerializeField] private int maxTryNumer = 100;
    [SerializeField] private int tryNumer;

    void Start()
    {
    }

    void Update()
    {
    }

    [ContextMenu("Generate")]
    public void GenerateSync()
    {
        Generate();
    }

    public async UniTask Generate()
    {
        if (mapParent)
        {
            DestroyImmediate(mapParent.gameObject);
        }

        mapParent = new GameObject("map").transform;
        mapParent.parent = transform;
        mapParent.localPosition = -new Vector3(mapSize.x, 0, mapSize.z) * scale / 2f;
        mapParent.localScale = Vector3.one * scale;
        tryNumer = 0;
        occupationMap.Clear();

        GenerateFloor();

        while (tryNumer < maxTryNumer)
        {
            tryNumer += GenerateOneRandom();
            if (tryNumer % 50 == 0)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(0.05f), ignoreTimeScale:true);
            }
        }
    }

    int RandomPick()
    {
        float value = Random.value * gridEntries.Sum(e => e.weight);
        int idx = 0;
        float curVal = 0;
        foreach (var e in gridEntries)
        {
            if (value < curVal + e.weight)
            {
                return idx;
            }

            idx++;
            curVal += e.weight;
        }

        throw new Exception($"WTF inside random pick. Value: {value}");
    }

    public void GenerateFloor()
    {
        var entry = floor;
        var go = entry.GetGO();
        var singleBoundary = entry.boundsOverride;
        if (singleBoundary == default)
        {
            throw new Exception("Floor boundaries must be set");
        }

        for (int x = 0; x < mapSize.x; x += singleBoundary.x)
        {
            for (int z = 0; z < mapSize.z; z += singleBoundary.z)
            {
                var instance = Instantiate(go, mapParent);
                instance.transform.localPosition = new Vector3(x, 0, z) + singleBoundary / 2;
            }
        }
    }

    public int GenerateOneRandom()
    {
        // pick random entry
        var idx = RandomPick();
        GridEntry entry = gridEntries[idx];
        var go = entry.GetGO();
        if (go == null && entry.boundsOverride == default)
        {
            throw new Exception("Noop must have boundaries overriden");
        }

        var singleBoundary = entry.boundsOverride == default ? GridBoundary(go) : entry.boundsOverride;
        var center = CenterForBoundary(singleBoundary);

        var arraySize = new Vector3Int(1, 0, 1);
        if (entry.array)
        {
            arraySize = entry.arraySize;
        }

        var boundary = Vector3Int.Scale(singleBoundary, arraySize);

        // pick rotation
        int rotationFactor = Random.Range(0, 4);
        if (rotationFactor % 2 == 1)
        {
            singleBoundary = new Vector3Int(singleBoundary.z, 0, singleBoundary.x);
            boundary = new Vector3Int(boundary.z, 0, boundary.x);
            arraySize = new Vector3Int(arraySize.z, 0, arraySize.x);
            center = new Vector3(center.z, 0, center.x);
        }

        // pick cell
        for (int try_ = 0; try_ < 100; try_++)
        {
            // random cell
            Vector3Int randomCell = new Vector3Int(Random.Range(0, mapSize.x), 0, Random.Range(0, mapSize.z));
            if (IsCellAvailableForBoundary(randomCell, boundary))
            {
                if (go == null)
                {
                    return try_ + 1;
                }

                // place entry
                for (int arrayOffsetX = 0; arrayOffsetX < arraySize.x; arrayOffsetX++)
                {
                    for (int arrayOffsetZ = 0; arrayOffsetZ < arraySize.z; arrayOffsetZ++)
                    {
                        var entryInstance = Instantiate(go, mapParent);
                        entryInstance.transform.localPosition = randomCell + center +
                                                                Vector3Int.Scale(singleBoundary,
                                                                    new Vector3Int(arrayOffsetX, 0, arrayOffsetZ));
                        entryInstance.transform.localPosition.Scale(mapParent.localScale);
                        entryInstance.transform.rotation = Quaternion.Euler(0, 90 * rotationFactor, 0);
                    }
                }

                return try_ + 1;
            }
        }

        return 100;
    }

    Vector3Int GridBoundary(GameObject go)
    {
        var meshes = go.GetComponentsInChildren<MeshFilter>().Select(x => x.sharedMesh).ToArray();
        var allVertices = meshes.SelectMany(x => x.vertices).ToArray();
        var minX = allVertices.Min(p => p.x);
        var maxX = allVertices.Max(p => p.x);
        var minZ = allVertices.Min(p => p.y);
        var maxZ = allVertices.Max(p => p.y);

        var xSpan = (int)Mathf.Ceil(maxX - minX);
        var zSpan = (int)Mathf.Ceil(maxZ - minZ);
        return new Vector3Int(xSpan, 0, zSpan);
    }

    Vector3 CenterForBoundary(Vector3Int boundary)
    {
        return new Vector3(0.5f * boundary.x, 0, 0.5f * boundary.z);
    }

    bool IsCellAvailableForBoundary(Vector3Int cell, Vector3Int boundary)
    {
        var maxBound = cell + boundary;
        if (maxBound.x > mapSize.x || maxBound.z > mapSize.z)
        {
            return false;
        }

        HashSet<Vector3Int> newOccupation = new HashSet<Vector3Int>();
        for (int dx = 0; dx < boundary.x; dx++)
        {
            for (int dz = 0; dz < boundary.z; dz++)
            {
                var _cell = cell + new Vector3Int(dx, 0, dz);
                if (occupationMap.Contains(_cell))
                {
                    return false;
                }

                newOccupation.Add(_cell);
            }
        }

        occupationMap.AddRange(newOccupation);
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        foreach (var vector3Int in occupationMap)
        {
            var pos = mapParent.transform.position + vector3Int + Vector3.one * 0.5f + Vector3.up * 2;
            var size = new Vector3(1, 0.1f, 1);
            pos.Scale(mapParent.localScale);
            size.Scale(mapParent.localScale);
            Gizmos.DrawWireCube(pos, size);
        }
    }
}