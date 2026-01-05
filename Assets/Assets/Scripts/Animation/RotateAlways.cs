using UnityEngine;

public class RotateAlways : MonoBehaviour
{
    [SerializeField] private Vector3 angularSpeed = Vector3.up * 3;
    [SerializeField] private Space space = Space.World;

    void Update()
    {
        transform.Rotate(angularSpeed * Time.deltaTime, space);
    }
}
