using UnityEngine;

public class RotateAlways : MonoBehaviour
{
    [SerializeField] private Vector3 angularSpeed = Vector3.up * 3;
    [SerializeField] private Space space = Space.World;
    [SerializeField] private bool dependOnParent = true;

    private Vector3 currentEAngle;

    private void Start()
    {
        currentEAngle = transform.rotation.eulerAngles;
    }

    void Update()
    {
        if (!dependOnParent)
        {
            currentEAngle += angularSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Euler(currentEAngle);
        }
        else
        {
            transform.Rotate(angularSpeed * Time.deltaTime, space);
        }
    }
}
