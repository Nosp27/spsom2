using System;
using Unity.Behavior;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Resolve navigation",
    description: "Resolve target point to avoid obstacle",
    category: "Action/Ship",
    id: "A97ADB84-03DE-4F4B-80B4-C2BD7A7DF3C7")]
public class ResolveNavigation : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> Destination;
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;

    protected override Status OnStart()
    {
        if (Destination.Value == default)
        {
            return Status.Failure;
        }

        var pos = Self.Value.transform.position;

        if (Freeway(pos, Destination))
        {
            TargetPosition.Value = Destination.Value;
            return Status.Success;
        }

        if (Freeway(TargetPosition, Destination) && Freeway(pos, TargetPosition))
        {
            return Status.Success;
        }

        var avoidPoint = GetAvoidPoint(pos, Destination.Value);

        if (avoidPoint == default)
        {
            return Status.Failure;
        }

        TargetPosition.Value = avoidPoint;
        return Status.Success;
    }

    private bool Freeway(Vector3 from, Vector3 to)
    {
        var distance = (to - from).magnitude;
        RaycastHit hit;
        bool obstacle = Physics.SphereCast(
            from,
            3f,
            to - from,
            out hit,
            distance,
            LayerMask.GetMask("Default")
        );
        if (hit.collider)
        {
            Debug.DrawLine(from, to, Color.blue);
            Debug.DrawLine(from, hit.point, Color.red);
        }
        else
        {
            Debug.DrawLine(from, to, Color.green);
        }

        return !obstacle;
    }

    private Vector3 GetAvoidPoint(Vector3 from, Vector3 to)
    {
        foreach (var distance in new int[] { 20, 40, 60 })
        {
            foreach (var angle in new int[] { 10, 30, 45, 90, -10, -30, -45, -90 })
            {
                var dir = to - from;
                var way = (Quaternion.Euler(0, angle, 0) * dir).normalized;
                var dest = from + way * distance;
                if (Freeway(from, dest))
                {
                    return dest;
                }
            }
        }


        return default;
    }
}