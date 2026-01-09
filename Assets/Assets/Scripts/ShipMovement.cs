using System;
using Assets.Scripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ShipMovement : MonoBehaviour
{
    // Configuration
    public bool inputControlled;
    public bool useAvoidance;
    public float navRadius;
    public bool reduceSpeed;
    public float maxSpeed;
    public float acceleration;
    public float deceleration;
    public float rotationSpeed;
    public float lateralDriftCompensation;
    public float tiltAmount;
    public float maxTiltAngle;

    public ParticleSystem[] engineParticles;
    public GameObject mesh;

    private Rigidbody rb;
    private float rbInitialDrag;
    private Vector3 velocity;
    private float currentAcceleration;
    private float angularVelocityValue;
    private Vector3 targetDirection;
    private float currentSpeed;
    private bool isMoving;
    private float speedMultiplier = 1f;
    private bool enginesEnabled = true;
    public bool EnginesEnabled => enginesEnabled;
    [NonSerialized] public Vector3 lastAvoidPoint;
    private Vector3 flightDestination;

    private InputAction toggleEngineAction;
    private InputAction brakeAction;

    public UnityEvent<bool> EngineSwitched = new();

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

        if (!inputControlled && useAvoidance)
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

    private void OnEnable()
    {
        if (rb)
        {
            velocity = rb.linearVelocity;
        }
    }

    void FixedUpdate()
    {
        HandleMovement();
        HandleRotation();
        ApplyVisualTilt();
        Debug.DrawRay(transform.position, velocity, Color.blue);
    }

    public void SetTarget(Vector3 target, float speedMultiplier = 1)
    {
        if (inputControlled)
        {
            return;
        }


        speedMultiplier = Mathf.Clamp01(speedMultiplier);
        if (reduceSpeed)
        {
            this.speedMultiplier =
                speedMultiplier * ReduceSpeedMultiplier(Vector3.Distance(transform.position, target));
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

        targetDirection = CursorController.CurrentMousePosition - transform.position;
    }

    private void UpdateAvoidPoint()
    {
        var newAvoidPoint =
            Navigation.MaybeGetAvoidPoint(transform.position, flightDestination, lastAvoidPoint, navRadius);
        if (newAvoidPoint != default)
        {
            lastAvoidPoint = newAvoidPoint;
            targetDirection = lastAvoidPoint - transform.position;
        }
    }

    public void ToggleShipEngines(bool? targetState)
    {
        enginesEnabled = targetState ?? !enginesEnabled;

        if (enginesEnabled && rb)
        {
            velocity = rb.linearVelocity;
        }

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
        EngineSwitched.Invoke(enginesEnabled);
    }

    private void HandleMovement()
    {
        if (!enginesEnabled)
        {
            return;
        }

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
            currentAcceleration =
                Mathf.Lerp(acceleration, acceleration * 0.2f, lerpFactor);
            currentSpeed = Mathf.Lerp(currentSpeed, maxSpeed * totalSpeedMultiplier,
                currentAcceleration * Time.fixedDeltaTime);
            Vector3 desiredVelocity = transform.forward * currentSpeed;
            velocity = Vector3.Lerp(velocity, desiredVelocity, currentAcceleration * Time.fixedDeltaTime);

            Vector3 lateralVelocity = Vector3.ProjectOnPlane(velocity, transform.forward);
            velocity -= lateralVelocity * (lateralDriftCompensation * Time.fixedDeltaTime);
        }

        rb.linearVelocity = new Vector3(velocity.x, 0, velocity.z);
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
        float engineIntensity = Mathf.Clamp01(currentAcceleration / acceleration);
        engineIntensity *= engineIntensity;
        engineIntensity *= totalSpeedMultiplier;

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