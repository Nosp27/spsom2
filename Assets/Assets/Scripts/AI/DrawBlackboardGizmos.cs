using System;
using System.Collections.Generic;
using Assets.Scripts;
using Unity.Behavior;
using UnityEditor;
using UnityEngine;


public class DrawBlackboardGizmos : MonoBehaviour
{
    private BlackboardReference bbr;
    
    private void Start()
    {
        bbr = GetComponent<BehaviorGraphAgent>().BlackboardReference;
    }

    private Dictionary<string, Vector3> AllPoints()
    {
        var result = new Dictionary<string, Vector3>();
        var allVars = bbr.Blackboard.Variables;
        foreach (var bbVar in allVars)
        {
            if (bbVar.Type != typeof(Vector3))
            {
                continue;
            }

            result[bbVar.Name] = (Vector3)bbVar.ObjectValue;
        }

        return result;
    }

    private void OnDrawGizmosSelected()
    {
        if (bbr == null)
        {
            return;
        }
        foreach (var kv in AllPoints())
        {
            var name_ = kv.Key;
            var val_ = kv.Value;
            Gizmos.DrawSphere(val_, 0.25f);
            Handles.Label(val_ + Vector3.up * 2f, name_);
        }


        var speedMsg = new string('#', (int)GetComponent<Rigidbody>().linearVelocity.magnitude);
        var speedMultiplierMsg = GetComponent<ShipMovement>().totalSpeedMultiplier.ToString();
        var spots = GetComponent<ShipDetector>().HasViewOnTarget;
        var shipMsg = $"{speedMultiplierMsg}\n v: {speedMsg}\n VOT: {spots}";
        Handles.Label(transform.position + Vector3.forward * 5, shipMsg);
    }
}