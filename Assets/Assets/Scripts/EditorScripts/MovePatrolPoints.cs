using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.EditorScripts
{
    [CustomEditor(typeof(EnemySpawnPoint))]
    public class MovePatrolPoints : Editor
    {
        private void OnSceneGUI()
        {
            var comp = target.GetComponent<EnemySpawnPoint>();
            var points = comp.patrolPoints;
            if (points == null || points.Length < 2)
            {
                return;
            }

            for (int i = 1; i < points.Length; i++)
            {
                points[i].point = Handles.FreeMoveHandle(points[i].point, 0.5f, Vector3.zero, Handles.RectangleHandleCap);
                points[i].point.y = 0;
            }

            for (int i = 0; i < points.Length; i++)
            {
                Handles.DrawLine(points[i].point, points[(i + 1) % points.Length].point);
            }
            
            Handles.Label(comp.transform.position + Vector3.forward * 2.5f, comp.shipConf);
        }
    }
}