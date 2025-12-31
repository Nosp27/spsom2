using System;
using UnityEngine;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class ShipWeaponLayout : MonoBehaviour
{
    public bool inputControlled;
    public int damage;
    public float projectileSpeed;
    public float range;
    public float fireRpm;
    public float heatLimit;
    public float heatCooldownRate;
    public bool autoFire;
    public float spreadAngle;
    public bool alternatingFire;
    public float alternationDelay;

    public GameObject projectilePrefab;
    public Transform[] firePoints;
    public ParticleSystem overheatParticles;

    private float nextFireTime;
    private float currentHeat;
    private bool isOverheated;
    private int currentFirePointIndex;
    private Vector3 currentAimTarget;
    private float ProjectileLifetime => range / projectileSpeed;
    private float FireDelay => 60f / fireRpm;
    private float SpreadHeated => Mathf.Lerp(spreadAngle, spreadAngle * 4, currentHeat / heatLimit);
    private InputAction attackAction;

    // Public events for UI
    public UnityEvent<float> OnHeatChanged;
    public UnityEvent<bool> OnOverheatChanged;
    
    void Awake()
    {
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("PlayerProjectile"));
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("NonPlayerProjectile"));
    }

    void Start()
    {
        OnHeatChanged = new UnityEvent<float>();
        OnOverheatChanged = new UnityEvent<bool>();
        if (inputControlled)
        {
            attackAction = InputSystem.actions.FindAction("Attack");
        }
    }

    public void SetAimTarget(Vector3 aimTarget)
    {
        currentAimTarget = aimTarget;
    }

    void Update()
    {
        if (inputControlled)
        {
            SetAimTarget(CursorController.CurrentMousePosition);
            if (attackAction.WasPerformedThisFrame() || (attackAction.inProgress && autoFire))
            {
                Fire();
            }
        }

        if (Time.time > nextFireTime)
        {
            UpdateHeat();
        }
    }

    public void Fire()
    {
        if (isOverheated) return;

        if (Time.time < nextFireTime)
        {
            return;
        }

        _Fire();
        nextFireTime = Time.time + FireDelay;
    }

    private void _Fire()
    {
        if (firePoints.Length == 0) return;

        if (alternatingFire && firePoints.Length > 1)
        {
            StaggeredFire();
        }
        else
        {
            foreach (var firePoint in firePoints)
            {
                CreateProjectile(firePoint);
            }
        }

        currentHeat += 1;
        if (currentHeat >= heatLimit)
        {
            StartOverheat();
        }

        OnHeatChanged?.Invoke(currentHeat / heatLimit);
    }

    private async UniTask StaggeredFire()
    {
        for (int i = 0; i < firePoints.Length; i++)
        {
            CreateProjectile(firePoints[currentFirePointIndex]);
            currentFirePointIndex = (currentFirePointIndex + 1) % firePoints.Length;

            if (i < firePoints.Length - 1)
                await UniTask.Delay(TimeSpan.FromSeconds(alternationDelay));
        }
    }

    private void CreateProjectile(Transform firePoint)
    {
        if (projectilePrefab == null) return;

        Vector3 spread = Vector3.zero;
        if (spreadAngle > 0)
        {
            spread = new Vector3(
                0,
                Random.Range(-SpreadHeated, SpreadHeated),
                0
            );
        }

        var initialRotation = Quaternion.LookRotation(
            currentAimTarget - firePoint.position, Vector3.up
        );

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, initialRotation);
        projectile.SetActive(true);

        if (spread != Vector3.zero)
        {
            projectile.transform.Rotate(spread);
        }

        Projectile projComponent = projectile.GetComponent<Projectile>();
        if (projComponent != null)
        {
            projComponent.Initialize(projectileSpeed, ProjectileLifetime, damage);
        }
        else
        {
            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 velocity = (firePoint.forward + spread.normalized * 0.1f) * projectileSpeed;
                rb.linearVelocity = velocity;
            }
        }

        Destroy(projectile, ProjectileLifetime);
    }

    private void UpdateHeat()
    {
        if (isOverheated) return;

        if (currentHeat > 0)
        {
            currentHeat -= heatCooldownRate * Time.deltaTime;
            currentHeat = Mathf.Clamp(currentHeat, 0, heatLimit);
            OnHeatChanged?.Invoke(currentHeat / heatLimit);
        }
    }

    private void StartOverheat()
    {
        isOverheated = true;
        OnOverheatChanged?.Invoke(true);

        if (overheatParticles != null)
            overheatParticles.Play();

        CoolDown();
    }

    private async UniTask CoolDown()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(currentHeat / heatCooldownRate));

        currentHeat = 0;
        isOverheated = false;
        OnOverheatChanged?.Invoke(false);
        OnHeatChanged?.Invoke(0);
    }
}