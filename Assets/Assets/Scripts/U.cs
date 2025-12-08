using UnityEngine;

public class U : MonoBehaviour
{
    public static bool FitsMask(GameObject obj, LayerMask mask)
    {
        return (mask.value & (1 << obj.layer)) != 0;
    }
}
