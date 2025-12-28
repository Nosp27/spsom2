using Unity.Behavior;
using UnityEngine;

public class U : MonoBehaviour
{
    public static bool FitsMask(GameObject obj, LayerMask mask)
    {
        return (mask.value & (1 << obj.layer)) != 0;
    }

    public static Node.Status ApplyCheckType(NicerBoolean checkType, bool value)
    {
        if (checkType == NicerBoolean.IS)
        {
            return value ? Node.Status.Success : Node.Status.Failure;
        }

        return !value ? Node.Status.Failure : Node.Status.Success;
    }
}
