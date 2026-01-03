using System;
using Assets.Scripts;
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
    [SerializeReference] public BlackboardVariable<bool> ResolveAlways;

    private ShipDetector sd;
    
    protected override Status OnStart()
    {
        
        if (!Player.Current)
        {
            return Status.Failure;
        }
        
        var self = Self.Value.transform;
        sd = self.GetComponent<ShipDetector>();
        if (!sd)
        {
            return Status.Failure;
        }
        
        var player = Player.Current.transform;

        if (sd.HasViewOnTarget)
        {
            Destination.Value = player.position - player.forward * 10 - player.right * 4;
            return Status.Success;
        }
        return Status.Failure;
    }
}