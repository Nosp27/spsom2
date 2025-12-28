using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


namespace Assets.Scripts.AI
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(
        name: "Vector3 ? default",
        description: "Check that Vector3 variable is not default",
        story: "Success if [Position] [CheckType] default",
        category: "Action/Ship",
        id: "810EC2FA-32BC-4252-8154-9ED371CE1AA4")]
    public class Vector3HasValue : Action
    {
        [SerializeReference] public BlackboardVariable<NicerBoolean> CheckType;
        [SerializeReference] public BlackboardVariable<Vector3> Position;
    
        protected override Status OnStart()
        {
            return U.ApplyCheckType(CheckType.Value, Position.Value == default);
        }
    }
}