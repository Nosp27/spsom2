using System;
using Assets.Scripts;
using Assets.Scripts.AI;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShipMovement : MonoBehaviour
{
    public bool inputControlled = true;

    public bool UseAvoidance = false;
    public float navRadius = 3f;

    public bool ReduceSpeed = false;

    [Header("Movement Settings")] [SerializeField]
    private float maxSpeed = 25f;

    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float deceleration = 6f;

    [Header("Rotation Settings")] [SerializeField]
    private float rotationSpeed = 2.5f;

    [SerializeField] private float lateralDriftCompensation = 2f;

    [Header("Visual Feedback")] [SerializeField]
    private float tiltAmount = .5f;

    [SerializeField] private float maxTiltAngle = 20f;
    [SerializeField] private ParticleSystem[] engineParticles;
    [SerializeField] private GameObject mesh;

    private Rigidbody rb;
    private float rbInitialDrag;
    private Vector3 velocity;
    private float angularVelocityValue;
    private Vector3 targetDirection;
    private float currentSpeed;
    private bool isMoving;
    private float speedMultiplier = 1f;
    private bool enginesEnabled = true;
    public bool EnginesEnabled => enginesEnabled;
    public Vector3 lastAvoidPoint;
    private Vector3 flightDestination;

    private InputAction toggleEngineAction;
    private InputAction brakeAction;

    // Braking
    private float speedMultiplierOverride = 1f;

    public float totalSpeedMultiplier => speedMultiplier * speedMultiplierOverride;


    void Start()
    {
        toggleEngineAction = InputSystem.actions.FindAction("ToggleEngine");
        brakeAction = InputSystem.actions.FindAction("Brake");
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = 0f;
        rb.angularDamping = 0.5f;

        if (rb == null)
        {
            Debug.LogError("Rigidbody component required!");
            return;
        }
    }

    private void OnDisable()
    {
        rb.linearVelocity = Vector3.zero;
    }

    void MaybeApplyDrag()
    {
        if (!inputControlled)
            return;

        if (brakeAction.IsPressed())
        {
            speedMultiplierOverride = 0.2f;
            if (!enginesEnabled)
            {
                rb.linearDamping = 2f;
            }
            else
            {
                rb.linearDamping = 0;
            }
        }
        else
        {
            speedMultiplierOverride = 1f;
            rb.linearDamping = 0;
        }
    }

    void Update()
    {
        if (inputControlled)
        {
            UpdateTargetForPlayerInput();    
        }
        if (!inputControlled && UseAvoidance)
        {
            UpdateAvoidPoint();
        }
        
        UpdateEngineParticles();
        
        if (inputControlled && toggleEngineAction.WasPressedThisFrame())
        {
            ToggleShipEngines(null);
        }

        MaybeApplyDrag();
    }

    void FixedUpdate()
    {
        HandleMovement();
        HandleRotation();
        ApplyVisualTilt();
    }

    public void SetTarget(Vector3 target, float speedMultiplier = 1)
    {
        if (inputControlled)
        {
            return;
        }

        
        speedMultiplier = Mathf.Clamp01(speedMultiplier);
        if (ReduceSpeed)
        {
            this.speedMultiplier = speedMultiplier * ReduceSpeedMultiplier(Vector3.Distance(transform.position, target));
        }
        else
        {
            this.speedMultiplier = speedMultiplier;
        }

        targetDirection = target - transform.position;
        flightDestination = target;
    }

    private void UpdateTargetForPlayerInput()
    {
        if (!inputControlled)
        {
            return;
        }

        targetDirection = CursorController.PlayerToPointerDirection;
    }

    private void UpdateAvoidPoint()
    {
        var newAvoidPoint = Navigation.MaybeGetAvoidPoint(transform.position, flightDestination, lastAvoidPoint, navRadius);
        if (newAvoidPoint != default)
        {
            lastAvoidPoint = newAvoidPoint;
            targetDirection = lastAvoidPoint - transform.position;
        }
    }

    public void ToggleShipEngines(bool? targetState)
    {
        enginesEnabled = targetState ?? !enginesEnabled;

        foreach (var ps in engineParticles)
        {
            if (enginesEnabled)
            {
                ps.Play(true);
            }
            else
            {
                ps.Stop(true);
            }
        }
    }

    private void HandleMovement()
    {
        isMoving = targetDirection.magnitude >= 1;
        if (!isMoving)
        {
            velocity = Vector3.Lerp(velocity, Vector3.zero, deceleration * Time.fixedDeltaTime);
            currentSpeed = Mathf.Lerp(currentSpeed, 0f, deceleration * Time.fixedDeltaTime);
        }
        else
        {
            var lerpFactor = Mathf.Clamp01(rb.linearVelocity.magnitude / maxSpeed);
            lerpFactor *= lerpFactor;
            var dampedAcceleration =
                Mathf.Lerp(acceleration, acceleration * 0.2f, lerpFactor);
            currentSpeed = Mathf.Lerp(currentSpeed, maxSpeed * totalSpeedMultiplier,
                dampedAcceleration * Time.fixedDeltaTime);
            Vector3 desiredVelocity = transform.forward * currentSpeed;
            velocity = Vector3.Lerp(velocity, desiredVelocity, dampedAcceleration * Time.fixedDeltaTime);

            Vector3 lateralVelocity = Vector3.ProjectOnPlane(velocity, transform.forward);
            velocity -= lateralVelocity * (lateralDriftCompensation * Time.fixedDeltaTime);
        }

        if (enginesEnabled)
        {
            rb.linearVelocity = new Vector3(velocity.x, 0, velocity.z);
        }
    }

    private void HandleRotation()
    {
        if (targetDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection, Vector3.up);
            Quaternion newRotation = Quaternion.Slerp(rb.rotation, targetRotation,
                rotationSpeed * Time.fixedDeltaTime);

            var delta = rb.rotation * Quaternion.Inverse(newRotation);
            delta.ToAngleAxis(out float angle, out Vector3 axis);
            angularVelocityValue = Vector3.Dot(angle * axis, Vector3.up);

            rb.MoveRotation(newRotation);
        }
    }

    private void ApplyVisualTilt()
    {
        float turnIntensity = -angularVelocityValue;
        float targetBankAngle = Mathf.Clamp(-turnIntensity * tiltAmount, -maxTiltAngle, maxTiltAngle);

        Quaternion targetTilt = Quaternion.Euler(0, 0, targetBankAngle);
        mesh.transform.localRotation = targetTilt;
    }

    private void UpdateEngineParticles()
    {
        float engineIntensity = Mathf.Clamp01(velocity.magnitude / maxSpeed);
        engineIntensity *= engineIntensity;

        foreach (var particles in engineParticles)
        {
            var emission = particles.emission;
            emission.rateOverTime = Mathf.Lerp(8f, 25f, engineIntensity);

            var main = particles.main;
            main.startSpeed = Mathf.Lerp(8f, 15f, engineIntensity);
            main.startSizeMultiplier = Mathf.Lerp(.7f, 1f, engineIntensity);
            main.startLifetime = Mathf.Lerp(0.2f, 0.4f, engineIntensity);
        }
    }

    float ReduceSpeedMultiplier(float distance)
    {
        return distance switch
        {
            < 15 => 0.1f,
            < 30 => 0.5f,
            < 50 => 0.9f,
            _ => 1f
        };
    }

//     void OnDrawGizmos()
//     {
//         if (Application.isPlaying)
//         {
//             Gizmos.color = Color.red;
//             Gizmos.DrawLine(transform.position, transform.position + velocity);
//
//             Gizmos.color = Color.green;
//             Gizmos.DrawLine(transform.position, transform.position + transform.forward * maxSpeed);
//
//             Gizmos.color = Color.blue;
//             Gizmos.DrawLine(transform.position, transform.position + targetDirection);
//             GUIStyle style = new GUIStyle();
//             style.normal.textColor = Color.white;
// #if UNITY_EDITOR
//             UnityEditor.Handles.Label(transform.position + Vector3.up * 3f, $"v {velocity.magnitude/maxSpeed}", style);
// #endif
//         }
//     }
}