using System;
using System.Linq;
using Assets.Scripts;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Find best Hide",
    description: "Get nearest hide place point",
    category: "Action/Ship",
    id: "60FE7510-21E2-4289-84CA-8B2D9116CFEC")]
public class FindBestHide : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> Radius;
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;

    private GameObject player;
    private Transform tr;
    private Vector3 playerVec;
    
    protected override Status OnStart()
    {
        player = Player.Current;
        tr = Self.Value.transform;
        playerVec = (player.transform.position - tr.position).normalized;
        if (!player)
        {
            return Status.Failure;
        }

        Collider best = BestObtacle();
        if (!best)
        {
            return Status.Failure;
        }

        TargetPosition.Value = PointBehindObstacle(best);
        return Status.Success;
    }

    private Collider BestObtacle()
    {
        var cols = Physics.OverlapSphere(tr.position, Radius.Value, LayerMask.GetMask("Default", "Dynamic"));
        return cols
            .Where(col => Vector3.Dot((col.transform.position - tr.position).normalized, playerVec) < 0.3f)
            .OrderBy(x => Vector3.Distance(tr.position, x.transform.position))
            .FirstOrDefault();
    }

    private Vector3 PointBehindObstacle(Collider obs)
    {
        var delta = 15 + Vector3.Dot(playerVec, obs.bounds.extents);
        return obs.bounds.center - playerVec * delta;
    }
}