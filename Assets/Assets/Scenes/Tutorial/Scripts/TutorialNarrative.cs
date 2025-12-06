using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialNarrative : MonoBehaviour
{
    private LevelController lc;
    private GameObject switchEnginesVisual;

    IEnumerator Start()
    {
        lc = FindAnyObjectByType<LevelController>();
        lc.SpawnPlayerShip(false);
        InputSystem.actions.FindActionMap("UI").Enable();
        UIController.SetDialogueWindow(true);
        var uiClick = InputSystem.actions.FindAction("Click");
        
        UIController.TypeDialogue("Hello pilot! Today you gonna complete some basic exersizes.");
        yield return new WaitUntil(() => uiClick.WasPressedThisFrame());
        UIController.TypeDialogue("Press \"E\" to run (or shut down) your engines!");
        yield return new WaitUntil(() => !uiClick.WasPressedThisFrame());
        yield return new WaitUntil(() => uiClick.WasPressedThisFrame());
        UIController.SetDialogueWindow(false);
        InputSystem.actions.FindActionMap("UI").Disable();
        InputSystem.actions.FindActionMap("SpaceFlight").Enable();
    }
}
