using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyShipAI : MonoBehaviour
{
    [Header("AI Behavior")] [SerializeField]
    private AIState currentState = AIState.Patrolling;

    [SerializeField] private float detectionRadius = 15f;
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float minEvadeDistance = 5f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Movement Behavior")] [SerializeField]
    private float patrolSpeed = .4f;

    [SerializeField] private float combatSpeed = .85f;
    [SerializeField] private float evasionSpeed = .9f;
    [SerializeField] private float waypointRadius = 3f;
    [SerializeField] private float predictionTime = 1.5f;

    [Header("Combat Behavior")] [SerializeField]
    private float firingAngleThreshold = 45f;

    [SerializeField] private float burstCooldown = 2f;
    [SerializeField] private int burstSize = 3;

    // References
    private Vector3 initialPosition;
    private Transform player => LevelController.player.transform;
    private ShipMovement movement;
    private ShipWeaponLayout weapons;
    private Rigidbody rb;
    private VisibilityController visibility;
    private List<string> debugLines = new();

    // AI State
    private enum AIState
    {
        Patrolling,
        Hunting,
        Attacking,
        Evading,
    }

    // Internal variables
    private Vector3 currentWaypoint;
    private Vector3 lastKnownPlayerPosition;
    private float lastDetectionTime;
    private int currentBurstCount = 0;
    private float lastBurstTime;

    // Flanking
    private Vector3 flankPosition;
    private bool isFlanking = false;

    // Debug
    private Vector3 debugTarget;

    void Start()
    {
        initialPosition = transform.position;
        movement = GetComponent<ShipMovement>();
        weapons = GetComponent<ShipWeaponLayout>();
        visibility = GetComponent<VisibilityController>();
        rb = GetComponent<Rigidbody>();

        SetRandomWaypoint();
    }

    private void log(string str)
    {
        debugLines.Add(str);
    }

    void Update()
    {
        debugLines = new();
        if (player == null)
        {
            log("player is null");
            return;
        }

        UpdateState();
        ExecuteState();

        debugTarget = GetCurrentTarget();
    }

    private void UpdateState()
    {
        bool canSeePlayer = CanSeePlayer();
        log($"can see player: {canSeePlayer}");
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case AIState.Patrolling:
                if (canSeePlayer)
                {
                    lastKnownPlayerPosition = player.position;
                    currentState = AIState.Hunting;
                    lastDetectionTime = Time.time;
                }

                break;

            case AIState.Hunting:
                if (canSeePlayer)
                {
                    lastKnownPlayerPosition = player.position;
                    lastDetectionTime = Time.time;

                    if (distanceToPlayer <= attackRange && CanSeePlayer())
                    {
                        currentState = AIState.Attacking;
                    }
                    else if (distanceToPlayer <= minEvadeDistance)
                    {
                        currentState = AIState.Evading;
                    }
                }
                else if (Time.time - lastDetectionTime > 5f)
                {
                    currentState = AIState.Patrolling;
                }

                break;

            case AIState.Attacking:
                if (!canSeePlayer || distanceToPlayer > attackRange * 1.2f)
                {
                    currentState = AIState.Hunting;
                }
                else if (distanceToPlayer <= minEvadeDistance || ShouldEvade())
                {
                    currentState = AIState.Evading;
                }

                break;

            case AIState.Evading:
                if (distanceToPlayer > minEvadeDistance * 1.5f && canSeePlayer)
                {
                    if (distanceToPlayer <= attackRange && CanSeePlayer())
                    {
                        currentState = AIState.Attacking;
                    }
                    else
                    {
                        currentState = AIState.Hunting;
                    }
                }

                break;
        }
    }

    private void ExecuteState()
    {
        switch (currentState)
        {
            case AIState.Patrolling:
                ExecutePatrolling();
                break;
            case AIState.Hunting:
                ExecuteHunting();
                break;
            case AIState.Attacking:
                ExecuteAttacking();
                break;
            case AIState.Evading:
                ExecuteEvading();
                break;
        }
    }

    private void ExecutePatrolling()
    {
        MoveToPosition(currentWaypoint, patrolSpeed);

        if (Vector3.Distance(transform.position, currentWaypoint) <= waypointRadius)
        {
            SetRandomWaypoint();
        }
    }

    private void ExecuteHunting()
    {
        Vector3 targetPosition = lastKnownPlayerPosition;
        MoveToPosition(targetPosition, combatSpeed);
    }

    private void ExecuteAttacking()
    {
        // Predict player position and maintain optimal distance
        Vector3 predictedPosition = PredictPlayerPosition();
        Vector3 idealPosition = GetIdealAttackPosition(predictedPosition);

        MoveToPosition(idealPosition, combatSpeed);

        // Aim and shoot
        AimAtPosition(predictedPosition);
        TryShoot();
    }

    private void ExecuteEvading()
    {
        Vector3 evadeDirection = (transform.position - player.position).normalized;
        Vector3 evadePosition = transform.position + evadeDirection * 10f;

        // Add some randomness to evasion
        evadePosition += Random.insideUnitSphere * 5f;
        evadePosition.y = 0;

        MoveToPosition(evadePosition, evasionSpeed);
    }

    private void MoveToPosition(Vector3 targetPosition, float speed)
    {
        var distance = Vector3.Distance(transform.position, targetPosition);
        speed = Mathf.Lerp(0.3f * speed, speed, Mathf.Clamp01(distance / 5f));
        movement.SetTarget(targetPosition, speed);
    }

    private void AimAtPosition(Vector3 targetPosition)
    {
        weapons.SetAimTarget(targetPosition);
    }

    private void TryShoot()
    {
        if (Time.time - lastBurstTime > burstCooldown && currentBurstCount < burstSize)
        {
            if (weapons != null && IsAimedAtPlayer())
            {
                weapons.Fire();
                currentBurstCount++;
                lastBurstTime = Time.time;

                if (currentBurstCount >= burstSize)
                {
                    currentBurstCount = 0;
                    lastBurstTime = Time.time + burstCooldown;
                }
            }
        }
    }

    private bool CanSeePlayer()
    {
        if (player == null) return false;

        return visibility.CanSeePoint(transform.position, player.position);
    }

    private Vector3 PredictPlayerPosition()
    {
        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        return player.position + playerRb.linearVelocity * predictionTime;
    }

    private Vector3 GetIdealAttackPosition(Vector3 playerPosition)
    {
        Vector3 toPlayer = (playerPosition - transform.position).normalized;
        float desiredDistance = attackRange * 0.7f;

        // Position to the side of player for better angles
        Vector3 sideOffset = Vector3.Cross(toPlayer, Vector3.up).normalized * 3f;

        return playerPosition - toPlayer * desiredDistance + sideOffset;
    }

    private void SetFlankPosition()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized;
        Vector3 flankDirection = Vector3.Cross(toPlayer, Vector3.up).normalized;

        if (Random.value > 0.5f) flankDirection *= -1;

        flankPosition = player.position + flankDirection * 6f;
        flankPosition.y = 0;
    }

    private bool ShouldEvade()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized;
        Vector3 playerForward = player.forward;

        float aimAngle = Vector3.Angle(playerForward, -toPlayer);
        return aimAngle < 30f && Random.value < 0.3f;
    }

    private bool IsAimedAtPlayer()
    {
        Vector3 toPlayer = (PredictPlayerPosition() - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, toPlayer);
        return angle <= firingAngleThreshold;
    }

    private void SetRandomWaypoint()
    {
        currentWaypoint = initialPosition + Random.insideUnitSphere * 25f;
        currentWaypoint.y = 0;
    }

    private Vector3 GetCurrentTarget()
    {
        switch (currentState)
        {
            case AIState.Patrolling: return currentWaypoint;
            case AIState.Hunting: return isFlanking ? flankPosition : lastKnownPlayerPosition;
            case AIState.Attacking: return GetIdealAttackPosition(PredictPlayerPosition());
            case AIState.Evading: return transform.position + (transform.position - player.position).normalized * 10f;
            default: return transform.position;
        }
    }

    // Debug visualization
//     void OnDrawGizmosSelected()
//     {
//         // Detection radius
//         Gizmos.color = Color.yellow;
//         Gizmos.DrawWireSphere(transform.position, detectionRadius);
//
//         // Attack range
//         Gizmos.color = Color.red;
//         Gizmos.DrawWireSphere(transform.position, attackRange);
//
//         // Current target
//         Gizmos.color = Color.blue;
//         Gizmos.DrawWireSphere(debugTarget, 1f);
//         Gizmos.DrawLine(transform.position, debugTarget);
//
//         // Last seen player position
//         Gizmos.color = Color.yellow;
//         Gizmos.DrawWireSphere(lastKnownPlayerPosition, Mathf.Lerp(1, 3, Time.time - lastDetectionTime));
//         Gizmos.DrawLine(transform.position, lastKnownPlayerPosition);
//
//         // State indicator
//         string lines = string.Join('\n', debugLines) + "\n" + currentState;
//         GUIStyle style = new GUIStyle();
//         style.normal.textColor = Color.white;
// #if UNITY_EDITOR
//         UnityEditor.Handles.Label(transform.position + Vector3.up * 3f, lines, style);
// #endif
//     }
}