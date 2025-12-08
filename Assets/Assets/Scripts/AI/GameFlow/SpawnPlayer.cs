using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Spawn player ship",
    description: "Spawn player ship in location",
    category: "Action/GameFlow",
    id: "CEEB8AAF-0A9C-4676-B217-BEFA5F4DB4E3")]
public class SpawnPlayer : Action
{
    [SerializeReference] public BlackboardVariable<bool> EnginesOn;
    [SerializeReference] public BlackboardVariable<GameObject> Location;
    [SerializeReference] public BlackboardVariable<GameObject> ShipPrefab;

    protected override Status OnStart()
    {
        if (Location == null || ShipPrefab == null)
        {
            return Status.Failure;
        }

        var lc = GameObject.FindAnyObjectByType<LevelController>();
        lc.SpawnPlayerShip(ShipPrefab.Value, Location.Value.transform.position, EnginesOn);
        return Status.Success;
    }
}