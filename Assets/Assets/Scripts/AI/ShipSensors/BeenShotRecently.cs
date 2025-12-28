using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


namespace Assets.Scripts.AI.ShipSensors
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(
        name: "BeenShotRecently",
        description: "Succeed if been shot at Self",
        category: "Action/Ship",
        id: "944877C9-DDFE-42E2-999A-81A4FC446C4E")]
    public class BeenShotRecently : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        [SerializeReference] public BlackboardVariable<float> RememberFor;
        private Damageable d;

        protected override Status OnStart()
        {
            d = Self.Value.GetComponent<Damageable>();
            if (!d)
            {
                return Status.Failure;
            }

            return d.BeenHitRecently(RememberFor) ? Status.Success : Status.Failure;
        }
    }
}