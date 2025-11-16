using System;
using UnityEngine;

public class VisibilityController : MonoBehaviour
{
    public static VisibilityController C;

    public float range;
    public float viewAngle;
    public LayerMask obstacleMask;
    private static GameObject player => LevelController.C.player;
    public GameObject[] hidables;

    void Start()
    {
        if (C)
        {
            throw new Exception("VisibilityController: standalone corrupted!");
        }

        C = this;
    }

    void Update()
    {
        foreach (var h in hidables)
        {
            EnsureHidable(h);
        }
    }

    void EnsureHidable(GameObject hidable)
    {
        if (CanSeePoint(hidable.transform.position))
        {
            hidable.SetActive(true);
        }
        else
        {
            hidable.SetActive(false);
        }
    }

    bool CanSeePoint(Vector3 point)
    {
        var playerPos = LevelController.playerPosition;
        if (Vector3.Distance(point, playerPos) > range)
        {
            return false;
        }

        var dir = point - playerPos;
        if (Vector3.Angle(InputController.PlayerToPointerDirection, dir) > viewAngle / 2)
        {
            return false;
        }
        
        Ray ray = new Ray(playerPos, dir);
        var inSight = !Physics.Raycast(ray, range, obstacleMask);
        if (inSight)
        {
            Debug.DrawRay(ray.origin, ray.direction.normalized * range);
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction.normalized * range, Color.red);
        }

        return inSight;
    }

    bool FitsMask(GameObject obj, LayerMask mask)
    {
        return (mask.value & (1 << obj.layer)) != 0;
    }
}