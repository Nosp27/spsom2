using UnityEngine;
using UnityEngine.InputSystem;

public class ShipMovement : MonoBehaviour
{
    [Header("Movement")]
    public float maxSpeed = 12f;
    public float acceleration = 25f;
    public float damping = 2f;
    public float driftRetention = 0.95f;    // 0.90 = heavy drift, 0.99 = very slippery

    [Header("Rotation")]
    public float rotationSpeed = 10f;
    public bool rotateTowardsVelocity = true;

    [Header("Player Control")]
    public bool isPlayer = false;
    public Camera playerCamera;

    private Vector3 currentVelocity;
    private Vector3 targetPosition;


    public void SetTarget(Vector3 position)
    {
        targetPosition = position;
    }

    void Update()
    {
        if (isPlayer)
        {
            targetPosition = InputController.CurrentMousePosition;
        }

        MoveShip();
        RotateShip();
    }

    void MoveShip()
    {
        var oldVecocity = currentVelocity;
        // Direction towards target
        Vector3 dir = (targetPosition - transform.position);
        if (dir.sqrMagnitude > 0.01f)
        {
            // Accelerate toward target
            Vector3 desiredVelocity = dir.normalized * maxSpeed;
            currentVelocity = Vector3.Lerp(currentVelocity, desiredVelocity, acceleration * Time.deltaTime);
        }

        // Light space damping (keeps drifting feeling)
        currentVelocity = Vector3.Lerp(currentVelocity, Vector3.zero, damping * Time.deltaTime);
        currentVelocity = Vector3.Lerp(oldVecocity, currentVelocity, driftRetention);

        transform.position += currentVelocity * Time.deltaTime;
    }

    void RotateShip()
    {
        if (!rotateTowardsVelocity) return;

        if (currentVelocity.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(currentVelocity, Vector3.up);
            transform.rotation =
                Quaternion.Lerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }
}
