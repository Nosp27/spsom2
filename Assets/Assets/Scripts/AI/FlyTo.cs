using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Fly to position",
    description: "Get position from blackboard and fly to it",
    category: "Action/Ship",
    id: "8830EEA2-8B97-4288-AF80-6931D61BF146")]
public class FlyTo : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;

    protected override Status OnUpdate()
    {
        if (TargetPosition.Value == default)
        {
            return Status.Failure;
        }
        
        if (Vector3.Distance(TargetPosition.Value, Self.Value.transform.position) < 10f)
        {
            return Status.Success;
        }
        
        Self.Value.GetComponent<ShipMovement>().SetTarget(TargetPosition.Value);

        return Status.Running;
    }
}
