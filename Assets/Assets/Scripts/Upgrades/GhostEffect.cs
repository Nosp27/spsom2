using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.Upgrades
{
    public class GhostEffect : MonoBehaviour
    {
        public float damagePerSecond;
        private ShipMovement _sm;
        private Damageable _dam;
        private SpriteRenderer _ghe;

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
            
            _ghe = _sm.transform.Find("ghost_effect").GetComponent<SpriteRenderer>();
            if (_ghe)
            {
                _ghe.DOFade(1, 0.8f);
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
                _ghe.DOFade(0, 0.2f);
            }
        }
    }
}