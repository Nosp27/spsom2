using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Cycle patrol points",
    description: "Get current or next patrol point from collection",
    category: "Action/Ship",
    id: "72A1D907-1707-42C0-8E3C-D1604E315A48\n")]
public class CyclePatrolPoints : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Points;
    [SerializeReference] public BlackboardVariable<Vector3> ResultPoint;
    [SerializeReference] public BlackboardVariable<int> PointIdx;
    [SerializeReference] public BlackboardVariable<float> ReachThreshold;

    protected override Status OnStart()
    {
        var points = Points.Value;
        if (points == null || points.Count == 0 || points[0] == null)
        {
            return Status.Failure;
        }

        if (ResultPoint.Value == default)
        {
            ResultPoint.Value = points[PointIdx.Value].transform.position;
            return Status.Success;
        }

        var currentPoint = points[PointIdx.Value];
        
        if (Vector3.Distance(currentPoint.transform.position, Self.Value.transform.position) < ReachThreshold.Value)
        {
            PointIdx.Value += 1;
            PointIdx.Value %= points.Count;
            ResultPoint.Value = points[PointIdx.Value].transform.position;
        }
        return Status.Success;
    }
}