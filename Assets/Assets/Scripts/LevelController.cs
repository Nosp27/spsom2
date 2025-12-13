using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelController : MonoBehaviour
{
    public static Vector3 playerPosition => player.transform.position;
    public static GameObject player { get; private set; }
    private void OnDestroy()
    {
        player = null;
    }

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
        SetDialogueMode(false);

        // InputSystem.actions.FindAction("Pause").started += x => Pause();
        // InputSystem.actions.FindAction("Resume").started += x => Resume();
    }

    public void SpawnPlayerShip(GameObject prefab, Vector3 location, bool engines)
    {
        player = Instantiate(prefab, location, Quaternion.identity);
        FindFirstObjectByType<VisibilityField>().controller = player.GetComponent<VisibilityController>();
        player.name = $"(player) {player.name}";
        player.GetComponent<ShipMovement>().ToggleShipEngines(engines);
        
        var cam = FindAnyObjectByType<CinemachineCamera>();
        cam.Target.TrackingTarget = player.transform;
    }
    
    public void SpawnEnemyShip(GameObject prefab, Vector3 spawnLocation)
    {
        var enemy = Instantiate(prefab, spawnLocation, Quaternion.identity);
        enemy.name = $"(enemy) {enemy.name}";
    }
    
    public void SetDialogueMode(bool mode)
    {
        if (mode)
        {
            DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 0f, 0.4f).SetUpdate(true);
            flightActionMap.Disable();
            uiActionMap.Enable();
            UIController.SetDialogueWindow(true);
        }
        else
        {
            DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 1f, 0.4f).SetUpdate(true);
            flightActionMap.Enable();
            uiActionMap.Disable();
            UIController.SetDialogueWindow(false);
        }
    }

    public static void Gameover()
    {
        player.GetComponent<Damageable>().Die();
        EffectsController.GameoverEffect();
        UIController.ShowGameoverWindow();
    }

    public static void SuccessfulExtraction()
    {
        UIController.ShowSuccessfulExtractWindow();
    }
}