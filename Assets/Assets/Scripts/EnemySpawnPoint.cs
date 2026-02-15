using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Configuration;
using Unity.Behavior;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

public class EnemySpawnPoint : MonoBehaviour
{
    public string shipConf;
    private SplineContainer spline;

    private List<Vector3> AbsPoints()
    {
        if (!spline)
        {
            spline = GetComponent<SplineContainer>();
        }

        if (!spline)
        {
            throw new Exception("No spline container found");
        }
        
        return spline.Spline.Knots
            .Select(k => (Vector3)k.Position)
            .Select(p => spline.transform.TransformPoint(p))
            .ToList();
    }

    private void OnDrawGizmos()
    {
        int i = 0;
        foreach (var p in AbsPoints())
        {
            var text = $"[ {i} ]";
            Handles.Label(p + Vector3.forward * 1.4f, text);
            i += 1;
        }
    }

    public void Spawn(Transform parent)
    {
        var enemyShip = ConfigOpts.LoadConf<ShipConf>(shipConf).Build();
        enemyShip.transform.position = transform.position;
        var points = AbsPoints();
        enemyShip.GetComponent<BehaviorGraphAgent>().Graph.BlackboardReference
            .SetVariableValue("PatrolPoints", points);
        enemyShip.transform.parent = parent;
        enemyShip.transform.position = points[0];
    }
}