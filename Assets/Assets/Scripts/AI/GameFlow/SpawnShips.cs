using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Spawn ships",
    description: "Spawn ships in specified locations",
    category: "Action/GameFlow",
    id: "EF7983F1-02E9-4423-AAE6-A3BDDD8C8282")]
public class SpawnShips : Action
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> Locations;
    [SerializeReference] public BlackboardVariable<GameObject> ShipPrefab;

    protected override Status OnStart()
    {
        if (Locations == null || ShipPrefab == null)
        {
            return Status.Failure;
        }

        var lc = GameObject.FindAnyObjectByType<LevelController>();
        foreach (var tr in Locations.Value)
        {
            var loc = tr.transform.position;
            lc.SpawnEnemyShip(ShipPrefab.Value, loc);
        }

        return Status.Success;
    }
}