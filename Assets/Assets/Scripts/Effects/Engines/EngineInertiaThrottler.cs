using UnityEngine;

namespace Assets.Scripts.Effects.Engines
{
    public class EngineInertiaThrottler : MonoBehaviour
    {
        private EngineVisual[] engines;

        private Vector3 lastPosition;
        private Vector3 lastVelocity;
        private Vector3 acc;
        public Vector3 accDirection => acc.normalized;
        public float accValue => acc.magnitude;

        private void Start()
        {
            lastPosition = transform.position;
            engines = GetComponentsInChildren<EngineVisual>();
        }

        private void UpdateAcc()
        {
            var newVelocity = (transform.position - lastPosition) / Time.deltaTime;
            var newAcc = (newVelocity - lastVelocity) / Time.deltaTime;
            acc = newAcc;
            lastPosition = transform.position;
            lastVelocity = newVelocity;
        }

        private void FixedUpdate()
        {
            UpdateAcc();
        }

        private void Update()
        {
            if (accValue > 1000)
            {
                print($"Too rapid vel change: {accValue}");
                return;
            }

            var mul = Mathf.Clamp(accValue, 0, 100) / 100;
            int i = 0;
            foreach (var e in engines)
            {
                var projection = -Vector3.Dot(e.transform.forward, accDirection);
                e.throttle = Mathf.Clamp01(projection * Mathf.Clamp(accValue, 0, 100) / 100);
                i++;
            }
        }
    }
}