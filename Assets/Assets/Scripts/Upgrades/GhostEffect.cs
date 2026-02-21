using UnityEngine;

namespace Assets.Scripts.Upgrades
{
    public class GhostEffect : MonoBehaviour
    {
        public float damagePerSecond;
        private ShipMovement _sm;
        private Damageable _dam;
        private MeshRenderer _ghe;

        private float oldLatDrift;
        private float oldRotationSpeed;
        
        private void OnEnable()
        {
            _sm = GetComponentInParent<ShipMovement>();
            _dam = _sm.GetComponent<Damageable>();
            oldLatDrift = _sm.lateralDriftCompensation;
            _sm.lateralDriftCompensation /= 4;
            oldRotationSpeed = _sm.rotationSpeed;
            _sm.rotationSpeed /= 2;
            
            _ghe = _sm.transform.Find("ghost_effect").GetComponent<MeshRenderer>();
            if (_ghe)
            {
                _ghe.enabled = true;
            }
        }

        private void Update()
        {
            if (_dam && damagePerSecond > 0)
            {
                _dam.TakeContinuousDamage(Time.deltaTime * damagePerSecond);
            }
        }

        private void OnDisable()
        {
            if (!_sm)
            {
                return;
            }
            
            _sm.lateralDriftCompensation = oldLatDrift;
            _sm.rotationSpeed = oldRotationSpeed;
            if (_ghe)
            {
                _ghe.enabled = false;
            }
        }
    }
}