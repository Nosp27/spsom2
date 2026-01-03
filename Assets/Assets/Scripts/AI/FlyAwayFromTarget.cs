using System;
using Assets.Scripts;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Fly away from position",
    description: "Get position from blackboard and fly away from it",
    story: "Fly away from player",
    category: "Action/Ship",
    id: "9CB806E8-09CF-46A0-B8B8-1D31495250E0")]
public class FlyAwayFromTarget : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        if (!Player.Current)
        {
            return Status.Failure;
        }
        
        var self = Self.Value;
        var targetPos = Player.Current.transform.position;
        if (targetPos == default)
        {
            return Status.Failure;
        }

        var awayPos = (self.transform.position - targetPos).normalized * 200;
        self.GetComponent<ShipMovement>().SetTarget(awayPos);

        return Status.Success;
    }
}