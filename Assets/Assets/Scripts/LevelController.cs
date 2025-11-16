using System;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    public static LevelController C;
    public static Vector3 playerPosition => C.player.transform.position;
    public GameObject player { get; private set; }

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform enemySpawnPoint;
    [SerializeField] private GameObject playerShipPrefab;
    [SerializeField] private GameObject enemyShipPrefab;

    
    
    private void Awake()
    {
        if (C)
        {
            throw new Exception("LevelController: standalone corrupted!");
        }
        C = this;
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("PlayerProjectile"));
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("NonPlayerProjectile"));
    }

    void Start()
    {
        SpawnPlayerShip();
        SpawnEnemyShip();
    }

    void SpawnPlayerShip()
    {
        player = Instantiate(playerShipPrefab, spawnPoint.position, Quaternion.identity);
        FindFirstObjectByType<VisibilityField>().controller = player.GetComponent<VisibilityController>();
        player.name = $"(player) {player.name}";
    }
    
    void SpawnEnemyShip()
    {
        var enemy = Instantiate(enemyShipPrefab, enemySpawnPoint.position, Quaternion.identity);
        enemy.name = $"(enemy) {enemy.name}";
    }

    void OnDrawGizmos()
    {
        if (spawnPoint)
        {
            Gizmos.DrawWireSphere(spawnPoint.position, 3);
        }
        
        if (enemySpawnPoint)
        {
            Gizmos.DrawWireSphere(enemySpawnPoint.position, 3);
        }
    }
}