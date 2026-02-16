using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    
    public static bool IsClearView(Vector3 from, Vector3 to, float radius)
    {
        var distance = (to - from).magnitude;
        RaycastHit hit;
        bool obstacle = Physics.SphereCast(
            from,
            radius,
            to - from,
            out hit,
            distance,
            LayerMask.GetMask("Default"),
            QueryTriggerInteraction.Ignore
        );
        if (hit.collider)
        {
            Debug.DrawLine(from, to, Color.blue);
            Debug.DrawLine(from, hit.point, Color.red);
        }
        else
        {
            Debug.DrawLine(from, to, Color.green);
        }

        return !obstacle;
    }
    
    public static bool IsClearViewRay(Vector3 from, Vector3 to)
    {
        var distance = (to - from).magnitude;
        RaycastHit hit;
        bool obstacle = Physics.Raycast(
            from,
            to - from,
            out hit,
            distance,
            LayerMask.GetMask("Default"),
            QueryTriggerInteraction.Ignore
        );
        return !obstacle;
    }

    public static Vector3Int[] Neighbours(Vector3Int pos)
    {
        return new[]
        {
            pos,
            pos + Vector3Int.right,
            pos + Vector3Int.forward,
            pos + Vector3Int.left,
            pos + Vector3Int.back,
            pos + Vector3Int.back + Vector3Int.right,
            pos + Vector3Int.back + Vector3Int.left,
            pos + Vector3Int.forward + Vector3Int.right,
            pos + Vector3Int.forward + Vector3Int.left,
        };
    }

    
    private static Dictionary<int, Damageable> _colDamageableCache = new();
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void OnBeforeSceneLoad()
    {
        Debug.Log("Static class initialized before first scene load.");
        SceneManager.sceneLoaded += (_, _) => _colDamageableCache.Clear();
        _colDamageableCache.Clear();
    }
    
    public static Damageable ColliderDamageable(Collider col)
    {
        if (col == null)
        {
            return null;
        }
        
        var id = col.GetInstanceID();
        if (!_colDamageableCache.ContainsKey(id))
        {
            _colDamageableCache[id] = col.GetComponentInParent<Damageable>();
        }

        return _colDamageableCache[id];
    }
}
