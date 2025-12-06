using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LevelController : MonoBehaviour
{
    public static Vector3 playerPosition => player.transform.position;
    public static GameObject player { get; private set; }

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform enemySpawnPoint;
    [SerializeField] private GameObject playerShipPrefab;
    [SerializeField] private GameObject enemyShipPrefab;
    
    private void Awake()
    {
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("PlayerProjectile"));
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("NonPlayerProjectile"));
    }

    void Start()
    {
        // SpawnPlayerShip(true);
        // SpawnEnemyShip();
    }

    public void SpawnPlayerShip(bool engines=false)
    {
        player = Instantiate(playerShipPrefab, spawnPoint.position, Quaternion.identity);
        FindFirstObjectByType<VisibilityField>().controller = player.GetComponent<VisibilityController>();
        player.name = $"(player) {player.name}";
        player.GetComponent<ShipMovement>().ToggleShipEngines(engines);
        
        var cam = FindAnyObjectByType<CinemachineCamera>();
        cam.Target.TrackingTarget = player.transform;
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

    public static void Gameover()
    {
        player.GetComponent<Damageable>().Die();
        EffectsController.GameoverEffect();
        UIController.ShowGameoverWindow();
    }
}