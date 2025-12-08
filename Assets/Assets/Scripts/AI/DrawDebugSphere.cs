using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;


[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Debug sphere at position",
    description: "Draw debug sphere at position",
    category: "Action/Ship",
    id: "518450AB-6E6F-4F49-BDEC-A630F7C4891B")]
public class DrawDebugSphere : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> Point;

    private GameObject debugSphere;

    protected override Status OnStart()
    {
        if (!debugSphere)
        {
            debugSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            debugSphere.GetComponent<MeshRenderer>().material.color = Color.red;
            debugSphere.GetComponent<Collider>().enabled = false;
        }

        if (Point == default)
        {
            return Status.Failure;
        }

        debugSphere.transform.position = Point.Value;
        
        return Status.Success;
    }
    
}