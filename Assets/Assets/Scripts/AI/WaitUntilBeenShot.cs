using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "WaitUntilBeenShot",
    description: "Succeed if been shot at Self",
    category: "Action/Ship",
    id: "944877C9-DDFE-42E2-999A-81A4FC446C4E")]
public class WaitUntilBeenShot : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    private Damageable d;
    private bool beenHit;

    protected override Status OnStart()
    {
        beenHit = false;
        d = Self.Value.GetComponent<Damageable>();
        if (!d)
        {
            return Status.Failure;
        }
        d.onHit.AddListener(Listener);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (beenHit)
        {
            if (d)
            {
                d.onHit.RemoveListener(Listener);
            }
            return Status.Success;
        }

        return Status.Running;
    }

    void Listener()
    {
        beenHit = true;
    }
}