using System;
using System.Collections.Generic;
using UnityEngine;

public class VisibilityController : MonoBehaviour
{
    public bool playerControlled;
    public float range = 50;
    public float viewAllRange = 5;
    public float viewAngle = 90;
    public LayerMask obstacleMask;
    public LayerMask hideablesMask;
    public static List<Hideable> allHidables = new();
    
    private void OnDestroy()
    {
        allHidables = new();
    }

    void Update()
    {
        if (!playerControlled)
        {
            return;
        }
        
        foreach (var h in allHidables)
        {
            EnsureHidable(h);
        }
    }

    void EnsureHidable(Hideable hidable)
    {
        if (!playerControlled || !hidable)
        {
            return;
        }
        
        if (CanSeePoint(transform.position, hidable.transform.position))
        {
            hidable.Remember(2);
            hidable.SetVisible(true);
        }
        else
        {
            hidable.SetVisible(false);
        }
    }

    public bool CanSeePoint(Vector3 source, Vector3 point)
    {
        var distance = Vector3.Distance(point, source);
        if (distance > range)
        {
            return false;
        }

        if (distance <= viewAllRange)
        {
            return true;
        }

        var dir = point - source;
        if (playerControlled && Vector3.Angle(CursorController.PlayerToPointerDirection, dir) > viewAngle / 2)
        {
            return false;
        }
        
        Ray ray = new Ray(source, dir);
        var inSight = !Physics.Raycast(ray, distance, obstacleMask);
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