using UnityEngine;

public class MeshRandomizer : MonoBehaviour
{
    [SerializeField] private Mesh[] meshes;
    [SerializeField] private bool randomizeOnInit;
    void Start()
    {
        if (randomizeOnInit)
        {
            Randomize();
        }
    }

    [ContextMenu("Randomize")]
    public void Randomize()
    {
        var mf = GetComponent<MeshFilter>();
        var col = GetComponent<MeshCollider>();
        var newmesh = meshes[Random.Range(0, meshes.Length)];
        mf.mesh = newmesh;
        if (col)
        {
            col.sharedMesh = newmesh;
        }
    }
}
