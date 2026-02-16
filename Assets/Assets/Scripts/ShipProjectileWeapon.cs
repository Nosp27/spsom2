using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;


namespace Assets.Scripts
{
    public class ShipProjectileWeapon : MonoBehaviour, IWeapon
    {
        public bool inputControlled;
        public float projectileSpeed;
        public int Damage { get; set; }
        public float Range { get; set; }
        public float fireRpm;

        public bool autoFire;
        public float spreadAngle;
        public bool alternatingFire;
        public float alternationDelay;

        public bool homing;

        public GameObject projectilePrefab;
        public Transform[] firePoints;

        private float nextFireTime;
        private int currentFirePointIndex;
        private Vector3 currentAimTarget;
        private float ProjectileLifetime => Range / projectileSpeed;
        private float FireDelay => 60f / fireRpm;

    
        public OverheatTracker __overheatTracker = new();
        public OverheatTracker Heat => __overheatTracker;

        private float SpreadHeated => Mathf.Lerp(spreadAngle, spreadAngle * 4, Heat.heatFactor);
        private InputAction attackAction;


    
        void Awake()
        {
            Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("PlayerProjectile"));
            Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("NonPlayerProjectile"));
        }

        void Start()
        {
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
                Heat.DissolveTick();
            }
        }

        public void Fire()
        {
            if (Heat.isOverheated) return;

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

            Heat.AddHeat(1);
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
                projComponent.Initialize(projectileSpeed, ProjectileLifetime, Damage, homing);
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
    }
}