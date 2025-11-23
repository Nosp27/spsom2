using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MapBoundsControl : MonoBehaviour
{
    public Transform[] mapCenters;

    [SerializeField] private float warningDistance = 70;
    [SerializeField] private float maxDistance = 80;
    private float distanceFromMapCenter;
    private bool inBounds;

    void Update()
    {
        if (!LevelController.player)
        {
            return;
        }
        
        distanceFromMapCenter = mapCenters.Min(
            x => Vector3.Distance(LevelController.playerPosition, x.position)
        );
        if (distanceFromMapCenter > maxDistance)
        {
            LevelController.Gameover();
        }
        if (inBounds && distanceFromMapCenter > warningDistance)
        {
            OnExceedMapBounds();
        } else if (!inBounds && distanceFromMapCenter < warningDistance)
        {
            OnReturnInMapBounds();
        }
    }

    public void OnExceedMapBounds()
    {
        
    }

    public void OnReturnInMapBounds()
    {
        
    }

    private void OnDrawGizmos()
    {
        if (mapCenters == null)
            return;
        
        Gizmos.color = Color.orange;
        foreach (var mc in mapCenters)
        {
            Gizmos.DrawWireMesh(GenerateMesh(warningDistance));   
        }
        Gizmos.color = Color.red;
        foreach (var mc in mapCenters)
        {
            Gizmos.DrawWireMesh(GenerateMesh(maxDistance));   
        }
        
    }
    
    public Mesh GenerateMesh(float radius)
    {
        var segmentsPerCircle = 32;
        var circleCenters = mapCenters.Select(x => x.position).ToArray();
        
        var mesh = new Mesh();
        mesh.name = "Merged Circles Mesh";
        
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        
        // Generate vertices and triangles for each circle
        for (int circleIndex = 0; circleIndex < circleCenters.Length; circleIndex++)
        {
            Vector3 center = circleCenters[circleIndex];
            int vertexOffset = vertices.Count;
            
            // Generate circle vertices
            for (int i = 0; i < segmentsPerCircle; i++)
            {
                float angle = i * (2f * Mathf.PI / segmentsPerCircle);
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;
                
                Vector3 vertex = center + new Vector3(x, 0, z);
                vertices.Add(vertex);
            }
            
            for (int i = 0; i < segmentsPerCircle; i++)
            {
                int current = vertexOffset + i;
                int next = vertexOffset + ((i + 1) % segmentsPerCircle);
                
                triangles.Add(current);
                triangles.Add(next);
                triangles.Add(next);
            }
        }
        
        // Assign vertices and triangles to mesh
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        
        // Recalculate normals and bounds
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        
        return mesh;
    }
}