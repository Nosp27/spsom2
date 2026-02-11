using System.Collections.Generic;
using System.Linq;
using Assets.Scripts;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class CellMap : MonoBehaviour
{
    public int globalSeed = 0;
    public int cellSize = 300;
    public bool withFog = true;
    private GameObject[] cellPrefabs;
    private Vector3Int playerCell;
    private int maxDistanceToRender = 2;

    private Dictionary<Vector3Int, GameObject> drawnCells = new();

    public int Distance(Vector3Int a, Vector3Int b)
    {
        var distance = a - b;
        return Mathf.Max(Mathf.Abs(distance.x), Mathf.Abs(distance.z));
    }


    async void Start()
    {
        cellPrefabs = Resources.LoadAll<GameObject>("ProceduralGrid/MapCells");
        if (withFog)
        {
            Instantiate(Resources.Load<GameObject>("Effects/FogPlane"));
        }
        await UniTask.WaitUntil(() => Player.Current);
        VisitSector(CellFromPosition(Player.Position));
    }

    public void VisitSector(Vector3Int pos)
    {
        foreach (var npos in U.Neighbours(pos))
        {
            EnsureDrawn(npos);
        }
    }

    private void EnsureDrawn(Vector3Int pos)
    {
        if (drawnCells.ContainsKey(pos))
        {
            return;
        }

        var center = pos * cellSize;
        var rand = new System.Random(SeedForCell(pos));
        var choice = cellPrefabs[rand.Next(cellPrefabs.Length)];
        var inst = Instantiate(choice, transform);
        inst.transform.localPosition = new Vector3(center.x, 0, center.z);
        inst.transform.localRotation = Quaternion.Euler(new Vector3(0, 90 * rand.Next(4), 0));
        drawnCells[pos] = inst;
        
        SpawnEnemies(inst);
    }

    private void SpawnEnemies(GameObject cellInstance)
    {
        var enemySpawns = cellInstance.GetComponentsInChildren<EnemySpawnPoint>();
        foreach (var sp in enemySpawns)
        {
            sp.Spawn(cellInstance.transform);
        }
    }

    public void RemoveAllDistantCells(Vector3Int pos)
    {
        var toRemove = drawnCells
            .Where(x => Distance(pos, x.Key) > maxDistanceToRender)
            .Select(x => x.Key).ToArray();

        if (toRemove.Length == 0)
        {
            return;
        }

        foreach (var rem in toRemove)
        {
            Destroy(drawnCells[rem]);
            drawnCells.Remove(rem);    
        }
    }

    private int SeedForCell(Vector3Int position)
    {
        return position.GetHashCode() + globalSeed;
    }
    
    public Vector3Int CellFromPosition(Vector3 position)
    {
        return new Vector3Int(Mathf.RoundToInt(position.x / cellSize), 0, Mathf.RoundToInt(position.z / cellSize));
    }

    void Update()
    {
        if (!Player.Current)
        {
            return;
        }

        var playerCellNow = CellFromPosition(Player.Position);
        if (playerCell == playerCellNow)
        {
            RemoveAllDistantCells(playerCell);
            return;
        }

        playerCell = playerCellNow;
        VisitSector(playerCellNow);
    }
}