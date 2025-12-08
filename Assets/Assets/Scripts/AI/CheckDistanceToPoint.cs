using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(
    name: "Check Distance to point",
    category: "Conditions",
    story: "distance between [Transform] and [Target] lt [Threshold]",
    id: "290A9FB6-1A63-4E98-A743-483E48A436B9")]
internal class CheckDistanceToPoint : Condition
{
    [SerializeReference] public BlackboardVariable<Transform> Transform;
    [SerializeReference] public BlackboardVariable<Vector3> Target;
    [SerializeReference] public BlackboardVariable<float> Threshold;

    public override bool IsTrue()
    {
        if (Transform.Value == null || Target.Value == default)
        {
            return false;
        }

        float distance = Vector3.Distance(Transform.Value.position, Target.Value);
        return distance <= Threshold.Value;
    }
}