using System;
using UnityEditor;
using UnityEngine;

[Serializable]
public struct PatrolPoint
{
    public Vector3 point;
    public float sleep;
}

public class EnemySpawnPoint : MonoBehaviour
{
    public string shipConf;
    public int nPatrolPoints = 3;
    public PatrolPoint[] patrolPoints;
    public Vector3 rootPos;

    private void OnValidate()
    {
        rootPos = transform.position;
        var oldLen = patrolPoints?.Length ?? 0;
        Array.Resize(ref patrolPoints, nPatrolPoints);
        if (nPatrolPoints > oldLen)
        {
            for (int i = oldLen; i < nPatrolPoints && i > 0; i++)
            {
                patrolPoints[i].point = patrolPoints[i - 1].point + Vector3.forward * 5;
            }
        }

        if (patrolPoints.Length > 0)
        {
            patrolPoints[0].point = transform.position;
        }
    }

    private void OnDrawGizmos()
    {
        if (Vector3.Distance(transform.position, rootPos) > 0.02f)
        {
            OnValidate();
        }
        var points = patrolPoints;
        for (int i = 0; i < points.Length; i++)
        {
            Gizmos.DrawWireSphere(points[i].point, 0.3f);
            Handles.DrawLine(points[i].point, points[(i + 1) % points.Length].point);
            if (points[i].sleep > 0)
            {
                Handles.Label(points[i].point + Vector3.forward * .7f, $"sleep {points[i].sleep}");
            }
        }
    }
}
