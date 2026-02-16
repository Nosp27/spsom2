using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts
{
    public class ShipBeamWeapon : MonoBehaviour
    {
        public bool inputControlled;
        public float range;
        public Transform debugAimTarget;
        public bool debugFiring;
        public string beamResource;
        private LineRenderer beam;
        private Transform beamEnd;
        private float nSecondsRelease = 0.1f;
        private Vector3 currentAimTarget;
        private float lastFireTime;

        private LayerMask hitMask;

        private void Start()
        {
            var beamInst = Instantiate(Resources.Load<GameObject>(beamResource), transform);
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
            
            SetBeam(default);
        }

        private void SetBeam(Vector3 target)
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

            var (to, collides) = BeamEndPoint(target);
            beam.SetPosition(0, transform.position);
            beam.SetPosition(1, to);
            
            if (collides)
            {
                if (!beamEnd.gameObject.activeInHierarchy)
                {
                    beamEnd.gameObject.SetActive(true);
                }
                beamEnd.position = to;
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
            lastFireTime = Time.time;
            SetBeam(currentAimTarget);
        }

        private (Vector3, bool) BeamEndPoint(Vector3 target)
        {
            RaycastHit hit;
            Ray ray = new Ray(transform.position, target - transform.position);
            bool hasHit = Physics.Raycast(ray, out hit, range, hitMask);

            Debug.DrawRay(ray.origin, ray.direction);
            if (hasHit)
            {
                return (hit.point, true);
            }

            return (transform.position + (target - transform.position).normalized * range, false);
        }

        private void Update()
        {
            if (lastFireTime == 0 || lastFireTime + nSecondsRelease * Time.deltaTime < Time.time)
            {
                SetBeam(default);
            }

            if (debugAimTarget && Keyboard.current.fKey.isPressed)
            {
                debugFiring = !debugFiring;
            }

            if (debugFiring)
            {
                Fire();
            }

            if (debugAimTarget)
            {
                SetAimTarget(debugAimTarget.position);
            }
        }
    }
}