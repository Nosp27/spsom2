using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Serialization;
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
    [SerializeReference] public BlackboardVariable<GameEventLabels> gameEventLabels;

    [SerializeReference] public BlackboardVariable<Vector3> Destination;
    [SerializeReference] public BlackboardVariable<float> MinForwardProjection;
    [SerializeReference] public BlackboardVariable<float> spotDistanceThreshold;
    [SerializeReference] public BlackboardVariable<float> loseDistanceThreshold;
    [SerializeReference] public BlackboardVariable<bool> ResolveAlways;
    [SerializeReference] public BlackboardVariable<bool> HasViewOnTarget;

    protected override Status OnStart()
    {
        if (!LevelController.player)
        {
            return Status.Failure;
        }

        var self = Self.Value.transform;
        Transform player = LevelController.player.transform;

        if (ResolveAlways && ResolveAlways.Value)
        {
            HasViewOnTarget.Value = true;
            Destination.Value = player.position - player.forward * 10 - player.right * 4;
            return Status.Success;
        }

        var proj = Vector3.Dot((player.position - self.position).normalized, self.forward);
        var distance = Vector3.Distance(player.position, self.position);
        var canSee = CanSee(self.position, player.position);
        if (
            proj >= MinForwardProjection.Value 
            && (distance < spotDistanceThreshold.Value || HasViewOnTarget && distance < loseDistanceThreshold.Value) 
            && canSee
        )
        {
            if (!HasViewOnTarget.Value)
            {
                GameEvents.Invoke(GameEventTypes.ENEMY_TRACKS_PLAYER, gameEventLabels.Value.labels);
            }

            HasViewOnTarget.Value = true;
            Destination.Value = player.position - player.forward * 10 - player.right * 4;
            return Status.Success;
        }

        if (HasViewOnTarget.Value)
        {
            GameEvents.Invoke(GameEventTypes.ENEMY_LOSES_PLAYER, gameEventLabels.Value.labels);
        }

        HasViewOnTarget.Value = false;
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