using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    [SerializeField] private bool flatUp = false;
    [SerializeField] private bool lockUp = false;
    private Camera cam;
    void Start()
    {
        cam = Camera.main;
    }
    
    void Update()
    {
        if (flatUp)
        {
            lookFlatUp();
        }
        else
        {
            lookAtCam();
        }
    }

    void lookAtCam()
    {
        if (!cam)
        {
            cam = Camera.main;
            return;
        }
        var lookVec = transform.position - cam.transform.position;
        if (lockUp)
        {
            lookVec.y = 0;
        }
        Quaternion rot = Quaternion.LookRotation(lookVec, Vector3.up);
        transform.rotation = rot;   
    }

    void lookFlatUp()
    {
        Quaternion rot = Quaternion.LookRotation(Vector3.down, Vector3.forward);
        transform.rotation = rot;
    }
}
