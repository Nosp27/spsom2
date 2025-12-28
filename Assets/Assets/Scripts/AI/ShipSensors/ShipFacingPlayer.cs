using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


namespace Assets.Scripts.AI.ShipSensors
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(
        name: "ShipFacingPlayer",
        description: "Succeed if ship is facing player",
        category: "Action/Ship",
        id: "E3874808-F359-41CB-9562-D69DE666DF6D")]
    public class ShipFacingPlayer : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        [SerializeReference] public BlackboardVariable<float> Threshold;

        protected override Status OnStart()
        {
            var player = LevelController.player;
            if (!player)
            {
                return Status.Failure;
            }

            var playerTr = player.transform;
            var tr = Self.Value.transform;
            
            var proj = Vector3.Dot((playerTr.position - tr.position).normalized, tr.forward);
            return proj > Threshold ? Status.Success : Status.Failure;
        }
    }
}