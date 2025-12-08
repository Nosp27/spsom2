using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(
    name: "Check is Vector3 not set",
    category: "Conditions",
    story: "[Vec] is not set",
    id: "883CB6FF-858F-4688-B268-3EE21843250F")]
internal class Vector3NotSet : Condition
{
    [SerializeReference] public BlackboardVariable<Vector3> Vec;

    public override bool IsTrue()
    {
        return Vec == default;
    }
}