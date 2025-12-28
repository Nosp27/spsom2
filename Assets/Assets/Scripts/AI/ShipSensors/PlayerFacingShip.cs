using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


namespace Assets.Scripts.AI.ShipSensors
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(
        name: "PlayerFacingShip",
        description: "Succeed if player is facing the ship",
        category: "Action/Ship",
        id: "8F644684-72E8-4643-B3AD-3B438EA91E5E")]
    public class PlayerFacingShip : Action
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
            
            var proj = Vector3.Dot((tr.position - playerTr.position).normalized, playerTr.forward);
            return proj > Threshold ? Status.Success : Status.Failure;
        }
    }
}