using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Is far from point",
    description: "Succeed if point is far from ship",
    category: "Action/Ship",
    id: "B4BE766E-A0B6-49DD-945C-0593F470ECE5")]
public class IsFarFromPoint : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;

    protected override Status OnUpdate()
    {
        if (TargetPosition.Value == default)
        {
            return Status.Failure;
        }
        
        if (Vector3.Distance(TargetPosition.Value, Self.Value.transform.position) > 3)
        {
            return Status.Success;
        }

        return Status.Failure;
    }
}
