using System;
using Assets.Scripts;
using DG.Tweening;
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
    private Vector3 wantTarget;
    private float currentSpeed;
    private bool isMoving;
    public float speedMultiplier = 1f;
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
    private Vector3 lastLinearVelocity;
    private Vector3 deltaV => rb.linearVelocity - lastLinearVelocity;

    void Start()
    {
        toggleEngineAction = InputSystem.actions.FindAction("ToggleEngine");
        brakeAction = InputSystem.actions.FindAction("Brake");
        rb = GetComponent<Rigidbody>();
        rb.angularDamping = 0.5f;

        if (rb == null)
        {
            Debug.LogError("Rigidbody component required!");
            return;
        }

        InitEngineParticles();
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
                // rb.linearDamping = 2f;
            }
            else
            {
                // rb.linearDamping = 0;
            }
        }
        else
        {
            speedMultiplierOverride = 1f;
            // rb.linearDamping = 0;
        }
    }

    void Update()
    {
        if (inputControlled)
        {
            UpdateTargetForPlayerInput();
        }
        else
        {
            UpdateTarget();
        }

        if (!inputControlled && useAvoidance)
        {
            UpdateAvoidPoint();
        }

        UpdateEngineParticles();

        if (inputControlled)
        {
            ToggleShipEngines(toggleEngineAction.IsPressed());
        }

        MaybeApplyDrag();
        lastLinearVelocity = rb.linearVelocity;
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
        Debug.DrawRay(transform.position, targetDirection, Color.blue);
        HandleMovement();
        HandleRotation();
        ApplyVisualTilt();
        // Debug.DrawRay(transform.position, velocity, Color.blue);
    }

    public void SetTarget(Vector3 target, float speedMultiplier = 1)
    {
        if (inputControlled)
        {
            return;
        }

        wantTarget = target;
        this.speedMultiplier = speedMultiplier;
    }

    private void UpdateTarget()
    {
        var target = wantTarget;
        speedMultiplier = Mathf.Clamp01(speedMultiplier);
        if (reduceSpeed)
        {
            speedMultiplier *= ReduceSpeedMultiplier(Vector3.Distance(transform.position, target));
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
        var newAvoidPoint = Navigation.MaybeGetAvoidPoint(
            transform.position, flightDestination, lastAvoidPoint, navRadius
        );

        var avoidanceDirection = Vector3.zero;

        if (newAvoidPoint != default)
        {
            avoidanceDirection += newAvoidPoint - transform.position;
            avoidanceDirection = avoidanceDirection.normalized * Mathf.Clamp(avoidanceDirection.magnitude, 0, 10f);
        }

        var proximityCorrection = Navigation.MaintainShipProximity(transform.position, targetDirection);
        if (proximityCorrection != default && avoidanceDirection != default)
        {
            avoidanceDirection = Vector3.Lerp(avoidanceDirection, proximityCorrection, 0.6f);
        } else
        {
            avoidanceDirection = proximityCorrection != default ? proximityCorrection : avoidanceDirection;
        }
        
        if (avoidanceDirection != default)
        {
            newAvoidPoint = transform.position + avoidanceDirection;
            lastAvoidPoint = newAvoidPoint;
            targetDirection = lastAvoidPoint - transform.position;
            Debug.DrawLine(transform.position, newAvoidPoint, Color.orange);
        }
    }

    public void ToggleShipEngines(bool? targetState)
    {
        var newEnginesEnabled = targetState ?? !enginesEnabled;
        if (newEnginesEnabled == enginesEnabled)
            return;

        enginesEnabled = newEnginesEnabled;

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

    private float[] ps_rateOverTime;
    private float[] ps_startSpeed;
    private float[] ps_startSize;
    private float[] ps_startLifetime;

    private void InitEngineParticles()
    {
        ps_rateOverTime = new float[engineParticles.Length];
        ps_startSpeed = new float[engineParticles.Length];
        ps_startSize = new float[engineParticles.Length];
        ps_startLifetime = new float[engineParticles.Length];

        for (int i = 0; i < engineParticles.Length; i++)
        {
            var particles = engineParticles[i];
            var main = particles.main;
            var emission = particles.emission;

            ps_rateOverTime[i] = emission.rateOverTimeMultiplier;
            ps_startSpeed[i] = main.startSpeedMultiplier;
            ps_startSize[i] = main.startSizeMultiplier;
            ps_startLifetime[i] = main.startLifetimeMultiplier;
        }
    }

    private void UpdateEngineParticles()
    {
        float engineIntensity = Mathf.Clamp01(currentAcceleration / acceleration);
        engineIntensity *= engineIntensity;
        engineIntensity *= totalSpeedMultiplier;

        for (int i = 0; i < engineParticles.Length; i++)
        {
            var particles = engineParticles[i];
            // velocity projection
            var vp = Mathf.Clamp(Vector3.Dot(deltaV, -particles.transform.forward), 0f, 1);
            var multiplier = engineIntensity * vp;
            //

            var main = particles.main;
            var emission = particles.emission;

            emission.rateOverTimeMultiplier = Mathf.Lerp(.85f, 1f, multiplier) * ps_rateOverTime[i];
            main.startSpeedMultiplier = Mathf.Lerp(.3f, 1, multiplier) * ps_startSpeed[i];
            main.startSizeMultiplier = Mathf.Lerp(0.6f, 1f, multiplier) * ps_startSize[i];
            main.startLifetimeMultiplier = Mathf.Lerp(.3f, 1f, multiplier) * ps_startLifetime[i];
        }
    }

    float ReduceSpeedMultiplier(float distance)
    {
        return distance switch
        {
            < 15 => 0.4f,
            < 30 => 0.7f,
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