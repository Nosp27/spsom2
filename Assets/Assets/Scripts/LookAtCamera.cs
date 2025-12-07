using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Camera cam;
    void Start()
    {
        cam = Camera.main;
    }
    
    void Update()
    {
        Quaternion rot = Quaternion.LookRotation(transform.position - cam.transform.position, Vector3.up);
        transform.rotation = rot;
    }
}
