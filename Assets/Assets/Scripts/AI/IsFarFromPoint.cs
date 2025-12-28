using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

public enum NicerBoolean
{
    IS_NOT = 0,
    IS = 1
}


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Check ship at point",
    description: "Check on ship reached a Vector3 point",
    story: "Ship [CheckType] at [TargetPosition]",
    category: "Action/Ship",
    id: "B4BE766E-A0B6-49DD-945C-0593F470ECE5")]
public class IsFarFromPoint : Action
{
    [SerializeReference] public BlackboardVariable<NicerBoolean> CheckType;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;

    protected override Status OnUpdate()
    {
        if (TargetPosition.Value == default)
        {
            return Status.Failure;
        }
        bool isAtPoint = Vector3.Distance(TargetPosition.Value, Self.Value.transform.position) < 3;
        bool isSuccess = CheckType.Value == NicerBoolean.IS ? isAtPoint : !isAtPoint;
        return isSuccess ? Status.Success : Status.Failure;
    }
}
