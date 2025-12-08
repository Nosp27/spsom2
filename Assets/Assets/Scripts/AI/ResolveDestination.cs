using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Resolve destination",
    description: "Resolve player position and best attack point",
    category: "Action/Ship",
    id: "7A4241B6-81B9-41AD-BD37-DC38B4930D19")]
public class ResolveDestination : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> Destination;
    [SerializeReference] public BlackboardVariable<GameObject> TrackedTarget;

    protected override Status OnStart()
    {
        if (LevelController.player == null)
        {
            return Status.Failure;
        }

        var self = Self.Value.transform;
        Transform player = LevelController.player.transform;
        var proj = Vector3.Dot((player.position - self.position).normalized, self.forward);
        if (proj > 0.4f && Vector3.Distance(player.position, self.position) < 50f &&
            CanSee(self.position, player.position))
        {
            TrackedTarget.Value = player.gameObject;
            Destination.Value = player.position - player.forward * 10 - player.right * 4;
            return Status.Success;
        }

        TrackedTarget.Value = null;
        return Status.Failure;
    }

    private bool CanSee(Vector3 from, Vector3 to)
    {
        var distance = (to - from).magnitude;
        RaycastHit hit;
        bool obstacle = Physics.Raycast(
            from,
            to - from,
            out hit,
            distance,
            LayerMask.GetMask("Default")
        );
        return !obstacle;
    }
}