using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Fire one shot",
    description: "Fire a shot at target if in range",
    category: "Action/Ship", 
    id: "ship_fire_one_shot")]
public class FireOneShot : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;
    [SerializeReference] public BlackboardVariable<int> FireRange;
    
    protected override Status OnUpdate()
    {
        var wl = Self.Value.GetComponent<ShipWeaponLayout>();
        if (!TargetGameObject.Value)
        {
            return Status.Failure;
        }

        var target = TargetGameObject.Value;

        if (Vector3.Distance(target.transform.position, Self.Value.transform.position) > FireRange)
        {
            return Status.Failure;
        }
        
        wl.SetAimTarget(target.transform.position);
        wl.Fire();

        return Status.Success;
    }
}