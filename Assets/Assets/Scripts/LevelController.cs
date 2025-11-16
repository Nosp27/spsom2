using System;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    public static LevelController C;
    public static Vector3 playerPosition => C.player.transform.position;
    public GameObject player { get; private set; }

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject playerShipPrefab;

    
    
    private void Awake()
    {
        if (C)
        {
            throw new Exception("LevelController: standalone corrupted!");
        }
        C = this;
    }

    void Start()
    {
        SpawnPlayerShip();
    }

    void SpawnPlayerShip()
    {
        player = Instantiate(playerShipPrefab, spawnPoint.position, Quaternion.identity);
        player.name = $"(player) {player.name}";
    }

    void OnDrawGizmos()
    {
        if (spawnPoint)
        {
            Gizmos.DrawWireSphere(spawnPoint.position, 3);
        }
    }
}