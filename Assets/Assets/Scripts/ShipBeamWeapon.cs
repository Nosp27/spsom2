using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts
{
    public class ShipBeamWeapon : MonoBehaviour, IWeapon
    {
        public bool inputControlled;
        public float Range { get; set; } = 20;
        public int Damage { get; set; } = 1;
        public Transform debugAimTarget;
        public bool debugFiring;
        public GameObject beamPrefab;
        private LineRenderer beam;
        private Transform beamEnd;
        private float nSecondsRelease = 0.1f;
        private Vector3 currentAimTarget;
        private float lastFireTime;

        public OverheatTracker __overheatTracker = new();
        public OverheatTracker Heat => __overheatTracker;

        private LayerMask hitMask;
        
        private InputAction attackAction;
        
        private void Start()
        {
            if (inputControlled)
            {
                attackAction = InputSystem.actions.FindAction("Attack");
            }
            
            var beamInst = Instantiate(beamPrefab, transform);
            beamInst.transform.localPosition = Vector3.zero;
            beam = beamInst.GetComponentInChildren<LineRenderer>();
            beam.useWorldSpace = true;
            beam.SetPosition(0, Vector3.zero);
            beamEnd = beamInst.transform.Find("end");

            if (inputControlled)
            {
                hitMask = LayerMask.GetMask("Default", "Enemy");
            }
            else
            {
                hitMask = LayerMask.GetMask("Default", "Player");
            }

            SetBeam(default, false);
        }

        private void SetBeam(Vector3 target, bool collides)
        {
            var oldSwitch = beam.gameObject.activeInHierarchy;
            var newSwitch = target != default;
            if (oldSwitch != newSwitch)
            {
                beam.gameObject.SetActive(newSwitch);
            }

            if (!newSwitch)
            {
                beamEnd.gameObject.SetActive(false);
                return;
            }

            beam.SetPosition(0, transform.position);
            beam.SetPosition(1, target);

            if (collides)
            {
                if (!beamEnd.gameObject.activeInHierarchy)
                {
                    beamEnd.gameObject.SetActive(true);
                }

                beamEnd.position = target;
                beamEnd.LookAt(transform.position);
            }
            else
            {
                beamEnd.gameObject.SetActive(false);
            }
        }

        public void SetAimTarget(Vector3 aimTarget)
        {
            currentAimTarget = aimTarget;
        }

        public void Fire()
        {
            if (Heat.isOverheated)
            {
                return;
            }

            Heat.AddHeat(1);

            lastFireTime = Time.time;
            var (target, col) = BeamEndPoint(currentAimTarget);
            var dmg = U.ColliderDamageable(col);
            if (dmg)
            {
                dmg.TakeContinuousDamage(Damage * Time.deltaTime);
            }

            SetBeam(target, (bool)col);
        }

        private (Vector3, Collider) BeamEndPoint(Vector3 target)
        {
            RaycastHit hit;
            Ray ray = new Ray(transform.position, target - transform.position);
            bool hasHit = Physics.Raycast(ray, out hit, Range, hitMask);

            Debug.DrawRay(ray.origin, ray.direction);
            if (hasHit)
            {
                return (hit.point, hit.collider);
            }

            return (transform.position + (target - transform.position).normalized * Range, null);
        }

        private void Update()
        {
            if (lastFireTime == 0 || lastFireTime + nSecondsRelease * Time.deltaTime < Time.time)
            {
                SetBeam(default, false);
                Heat.DissolveTick();
            }

            if (inputControlled)
            {
                SetAimTarget(CursorController.CurrentMousePosition);
                if (attackAction.WasPerformedThisFrame() || (attackAction.inProgress))
                {
                    Fire();
                }
            }
        }
    }
}