using System.Collections.Generic;
using UnityEngine;


public class PatrolPathCoordinator : MonoBehaviour
{
    private int cycleIdx;
    private List<List<Transform>> allPaths;
    private Dictionary<GameObject, List<Transform>> pathAssignment;

    private void Start()
    {
        pathAssignment = new Dictionary<GameObject, List<Transform>>();
        allPaths = new List<List<Transform>>();
        for (int i = 0; i < transform.childCount; i++)
        {
            var paths = new List<Transform>();
            print(i);
            var pathGroup = transform.GetChild(i);
            for (int j = 0; i < pathGroup.childCount; j++)
            {
                paths.Add(pathGroup.GetChild(j));
            }

            allPaths.Add(paths);
        }
    }

    public List<Transform> GetPathForObject(GameObject go)
    {
        if (!pathAssignment.ContainsKey(go))
        {
            pathAssignment[go] = allPaths[cycleIdx];
            cycleIdx++;
            cycleIdx %= allPaths.Count;
        }
        return pathAssignment[go];
    }

    private void OnDrawGizmos()
    {
        if (allPaths == null || allPaths.Count == 0)
        {
            return;
        }
        foreach (var path in allPaths)
        {
            if (path.Count < 2)
            {
                continue;
            }
            for (int j = 0; j < path.Count; j++)
            {
                var pathPoint = path[j];
                Gizmos.DrawWireSphere(pathPoint.position, 3f);
                Debug.DrawLine(pathPoint.position, path[(j+1) % path.Count].position, Color.gold);
            }
        }
    }
}
