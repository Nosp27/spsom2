using System;
using System.Collections;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LevelController : MonoBehaviour
{
    public static Vector3 playerPosition => player.transform.position;
    public static GameObject player { get; private set; }
    private void OnDestroy()
    {
        player = null;
    }

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform enemySpawnPoint;
    [SerializeField] private GameObject playerShipPrefab;
    [SerializeField] private GameObject enemyShipPrefab;

    private InputActionMap flightActionMap;
    private InputActionMap uiActionMap;
    
    private void Awake()
    {
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("PlayerProjectile"));
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("NonPlayerProjectile"));
    }

    void Start()
    {
        flightActionMap = InputSystem.actions.FindActionMap("SpaceFlight");
        uiActionMap = InputSystem.actions.FindActionMap("UI");

        InputSystem.actions.FindAction("Pause").started += x => Pause();
        InputSystem.actions.FindAction("Resume").started += x => Resume();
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

    public void Pause()
    {
        print("Pause");
        DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 0f, 0.4f).SetUpdate(true);
        flightActionMap.Disable();
        uiActionMap.Enable();
    }
    
    public void Resume()
    {
        DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 1f, 0.4f).SetUpdate(true);
        flightActionMap.Enable();
        uiActionMap.Disable();
    }

    public static void Gameover()
    {
        player.GetComponent<Damageable>().Die();
        EffectsController.GameoverEffect();
        UIController.ShowGameoverWindow();
    }
}