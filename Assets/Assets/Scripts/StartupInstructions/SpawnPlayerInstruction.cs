using System;
using System.Collections.Generic;
using Assets.Scripts;
using Cysharp.Threading.Tasks;
using Unity.AppUI.MVVM;
using Unity.Behavior;
using Unity.Cinemachine;
using UnityEngine;

public class SpawnPlayerInstruction : BaseStartupInstruction
{
    public GameObject prefab;

    public Transform location;

    public override async UniTask Execute()
    {
        if (!Application.isPlaying)
        {
            return;
        }
        var player = Instantiate(prefab, location.position, location.rotation);
        FindFirstObjectByType<VisibilityField>().controller = player.GetComponent<VisibilityController>();
        player.name = $"(player) {player.name}";
        player.GetComponent<ShipMovement>().ToggleShipEngines(false);
        
        var cam = FindAnyObjectByType<CinemachineCamera>();
        cam.Target.TrackingTarget = player.transform;
        Player.Current = player;
        await UniTask.Yield();
    }
}
