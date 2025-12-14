using System.Collections.Generic;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelController : MonoBehaviour
{
    public static Vector3 playerPosition => player.transform.position;
    public static GameObject player { get; set; }

    public List<BaseStartupInstruction> StartupInstructions;
    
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
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("Enemy"));
    }

    void Start()
    {
        flightActionMap = InputSystem.actions.FindActionMap("SpaceFlight");
        uiActionMap = InputSystem.actions.FindActionMap("UI");
        SetDialogueMode(false);

        foreach (var startupInstruction in StartupInstructions)
        {
            startupInstruction.Execute();
        }

        // InputSystem.actions.FindAction("Pause").started += x => Pause();
        // InputSystem.actions.FindAction("Resume").started += x => Resume();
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