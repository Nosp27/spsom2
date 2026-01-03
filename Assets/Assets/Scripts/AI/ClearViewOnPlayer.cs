using System;
using Assets.Scripts;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Clear view on player",
    description: "Succeed if has clear view on player",
    category: "Action/Ship",
    id: "840196CF-6040-49CF-A817-FF3D79187828")]
public class ClearViewOnPlayer : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        if (!Player.Current)
        {
            return Status.Failure;
        }
        
        var selfPos = Self.Value.transform.position;
        var targetPos = Player.Current.transform.position;
        return U.IsClearView(selfPos, targetPos, 1f) ? Status.Success : Status.Failure;
            ;
    }
}