using System.Collections.Generic;
using Unity.Behavior;
using Unity.Cinemachine;
using UnityEngine;

public class SpawnPlayerInstruction : BaseStartupInstruction
{
    public GameObject prefab;

    public Transform location;

    public override void Execute()
    {
        var player = Instantiate(prefab, location.position, location.rotation);
        FindFirstObjectByType<VisibilityField>().controller = player.GetComponent<VisibilityController>();
        player.name = $"(player) {player.name}";
        player.GetComponent<ShipMovement>().ToggleShipEngines(false);
        
        var cam = FindAnyObjectByType<CinemachineCamera>();
        cam.Target.TrackingTarget = player.transform;
        LevelController.player = player;
    }
}
