using UnityEngine;

public class GuidingLight : MonoBehaviour
{
    [SerializeField] private float minDistance = 3;
    [SerializeField] private float maxDistance = 5;
    private MeshRenderer renderer;
    private Material mat;
    private float maxAlpha = 1;

    private int targetSwitchDirection = 0;

    private void Start()
    {
        renderer = GetComponent<MeshRenderer>();
        mat = renderer.material;
    }

    private void Update()
    {
        var player = LevelController.player;
        float v, distance;
        if (!player)
        {
            v = 0;
            distance = 0;
        }
        else
        {
            distance = Vector3.Distance(player.transform.position, transform.position);
            v = Mathf.Clamp(distance - minDistance, 0, maxDistance - minDistance) / maxDistance;
            v = Mathf.Sqrt(v);   
        }
        var newColor = mat.color;
        newColor.a = Mathf.Lerp(0, 1, v);
        mat.color = newColor;
        if (distance < minDistance)
        {
            maxAlpha = 0.5f;
        }
    }

    public void FollowSwitchDirection()
    {
        
    }
    
    
}