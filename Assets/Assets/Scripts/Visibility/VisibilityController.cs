using System.Collections.Generic;
using UnityEngine;

public class VisibilityController : MonoBehaviour
{
    public bool playerControlled;
    public float viewRange = 50;
    public float viewAllRange = 5;
    public float viewAngle = 90;
    public LayerMask obstacleMask;
    public static List<Hideable> allHidables = new();
    
    private void OnDestroy()
    {
        if (playerControlled)
        {
            allHidables = new();
        }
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
        if (!playerControlled || !hidable || !hidable.enabled)
        {
            return;
        }
        
        if (CanSeePoint(transform.position, hidable.transform.position))
        {
            hidable.Remember(0.5f);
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
        if (distance > viewRange)
        {
            return false;
        }

        if (distance <= viewAllRange)
        {
            return true;
        }

        var dir = point - source;
        var playerToPointerDirection = CursorController.CurrentMousePosition - transform.position;
        if (playerControlled && Vector3.Angle(playerToPointerDirection, dir) > viewAngle / 2)
        {
            return false;
        }
        
        Ray ray = new Ray(source, dir);
        var inSight = !Physics.Raycast(ray, distance, obstacleMask, QueryTriggerInteraction.Ignore);
        if (inSight)
        {
            Debug.DrawRay(ray.origin, ray.direction.normalized * viewRange);
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction.normalized * viewRange, Color.red);
        }

        return inSight;
    }
}