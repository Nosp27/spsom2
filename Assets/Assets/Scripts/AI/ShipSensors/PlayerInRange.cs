using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


namespace Assets.Scripts.AI.ShipSensors
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(
        name: "Player range check",
        description: "Succeed if player is (or is not) in range",
        story: "Player [CheckType] in [Range]",
        category: "Action/Ship",
        id: "1A3E00E3-6275-452D-990D-EA1127A5C881")]
    public class PlayerInRange : Action
    {
        [SerializeReference] public BlackboardVariable<NicerBoolean> CheckType;
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        [SerializeReference] public BlackboardVariable<float> Range;

        protected override Status OnStart()
        {
            var player = LevelController.player;
            if (!player)
            {
                return Status.Failure;
            }

            var playerTr = player.transform;
            var tr = Self.Value.transform;

            bool inRange = Vector3.Distance(playerTr.position, tr.position) < Range;
            bool isSuccess = CheckType.Value == NicerBoolean.IS ? inRange : !inRange;
            return isSuccess ? Status.Success : Status.Failure;
        }
    }
}