using System.Collections;
using UnityEngine;

public class TutorialNarrative : MonoBehaviour
{
    private LevelController lc;
    private GameObject switchEnginesVisual;

    IEnumerator Start()
    {
        lc = FindAnyObjectByType<LevelController>();
        lc.SpawnPlayerShip(false);
        var player = LevelController.player;
        var sm = player.GetComponent<ShipMovement>();
        var wl = player.GetComponent<ShipWeaponLayout>();
        sm.enabled = false;
        wl.enabled = false;
        UIController.SetDialogueWindow(true);
        UIController.TypeDialogue("Press \"E\" to run (or shut down) your engines!");
        yield return new WaitUntil(() => InputController.Click);
        UIController.SetDialogueWindow(false);
        sm.enabled = true;
        wl.enabled = true;
    }
}
