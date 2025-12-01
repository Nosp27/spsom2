using System;
using System.Collections;
using UnityEngine;

public class TutorialNarrative : MonoBehaviour
{
    private LevelController lc;

    private GameObject switchEnginesVisual;
    
    private GameObject flyToVisual1;
    private Transform flyToTarget1;
    
    private GameObject shootVisual;
    
    private GameObject flyToVisual2;
    private Transform flyToTarget2;
    
    private GameObject missionCompleted;

    private void Start()
    {
        lc = FindAnyObjectByType<LevelController>();
        lc.SpawnPlayerShip(false);
        var player = LevelController.player;
    }

    IEnumerator Start1()
    {
        foreach (var go in new [] {switchEnginesVisual, flyToVisual1, shootVisual, flyToVisual2, missionCompleted})
        {
            go.SetActive(false);
        }
        
        lc = FindAnyObjectByType<LevelController>();
        lc.SpawnPlayerShip(false);
        var player = LevelController.player;
        player.GetComponent<ShipWeaponLayout>().enabled = false;
        var playerMovement = player.GetComponent<ShipMovement>();
        yield return null;
        switchEnginesVisual.SetActive(true);
        yield return new WaitUntil(() => playerMovement.EnginesEnabled);
        switchEnginesVisual.SetActive(false);
        flyToVisual1.SetActive(true);
        yield return new WaitUntil(() => Vector3.Distance(player.transform.position, flyToTarget1.position) < 10f);
        flyToVisual1.SetActive(false);
        shootVisual.SetActive(true);
        player.GetComponent<ShipWeaponLayout>().enabled = true;
        yield return new WaitUntil(() => shootVisual.GetComponentsInChildren<Damageable>().Length == 0);
        shootVisual.SetActive(false);
        flyToVisual2.SetActive(true);
        yield return new WaitUntil(() => Vector3.Distance(player.transform.position, flyToTarget2.position) < 10f);
        flyToVisual2.SetActive(false);
        missionCompleted.SetActive(true);
    }
}
