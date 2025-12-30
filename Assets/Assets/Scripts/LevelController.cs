using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelController : MonoBehaviour
{
    public List<BaseStartupInstruction> StartupInstructions;

    private InputActionMap flightActionMap;
    private InputActionMap uiActionMap;
    
    private void Awake()
    {
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("Enemy"));
    }

    async void Start()
    {
        flightActionMap = InputSystem.actions.FindActionMap("SpaceFlight");
        uiActionMap = InputSystem.actions.FindActionMap("UI");
        SetDialogueMode(false);
        GameEvents.AddListener(GameEventTypes.DAMAGEABLE_DESTROYED, x => { if (x.Contains("type=player")) Gameover();});

        foreach (var startupInstruction in StartupInstructions)
        {
            await startupInstruction.Execute();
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
        EffectsController.GameoverEffect();
        UIController.ShowGameoverWindow();
    }

    public static void SuccessfulExtraction()
    {
        UIController.ShowSuccessfulExtractWindow();
    }
}