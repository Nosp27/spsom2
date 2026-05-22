using System;
using UnityEngine;

namespace Assets.Scripts.Effects.Engines
{
    public class EngineVisual : MonoBehaviour
    {
        [Serializable]
        public struct PS_Data
        {
            public float rate;
            public float speed;
            public float size;
            public float lifetime;
            public bool assigned;

            public PS_Data(ParticleSystem ps)
            {
                rate = ps.emission.rateOverTimeMultiplier;
                speed = ps.main.startSpeedMultiplier;
                size = ps.main.startSizeMultiplier;
                lifetime = ps.main.startLifetimeMultiplier;
                assigned = true;
            }

            public void Apply(ParticleSystem ps)
            {
                if (!assigned)
                {
                    Debug.Log($"Tried to apply unassigned PS_Data on ps {ps.name}!");
                    return;
                }
                
                var main = ps.main;
                var emission = ps.emission;

                emission.rateOverTimeMultiplier = rate;
                main.startSpeedMultiplier = speed;
                main.startSizeMultiplier = size;
                main.startLifetimeMultiplier = lifetime;
            }

            public static PS_Data Lerp(PS_Data a, PS_Data b, float t)
            {
                if (!a.assigned || !b.assigned)
                {
                    throw new Exception("Unassigned operand");
                }
                
                if (t <= 0)
                {
                    return a;
                }

                if (t >= 1)
                {
                    return b;
                }

                return new PS_Data
                {
                    rate = Mathf.Lerp(a.rate, b.rate, t),
                    speed = Mathf.Lerp(a.speed, b.speed, t),
                    size = Mathf.Lerp(a.size, b.size, t),
                    lifetime = Mathf.Lerp(a.lifetime, b.lifetime, t),
                    assigned =  true,
                };
            }
        }

        private float _lastCommitedThrottle;
        [Range(0f, 1f)] public float throttle;

        private ParticleSystem ps;

        [ContextMenuItem("Capture", "CaptureMin")]
        public PS_Data min;

        [ContextMenuItem("Capture", "CaptureMax")]
        public PS_Data max;

        public bool enginesEnabled = true;


        private void Start()
        {
            ps = GetComponent<ParticleSystem>();
        }

        private void OnValidate()
        {
            if (!ps)
            {
                ps = GetComponent<ParticleSystem>();
            }
            if (!Mathf.Approximately(_lastCommitedThrottle, throttle) && min.assigned && max.assigned)
            {
                PS_Data.Lerp(min, max, throttle).Apply(ps);
            }
        }

        private void Update()
        {
            if (!Mathf.Approximately(_lastCommitedThrottle, throttle) && min.assigned && max.assigned)
            {
                PS_Data.Lerp(min, max, throttle).Apply(ps);
            }

            if (throttle < 0.003f && enginesEnabled)
            {
                ps.Stop(true);
                enginesEnabled = false;
            }
            if (throttle > 0.003f && !enginesEnabled)
            {
                ps.Play(true);
                enginesEnabled = true;
            }
        }

        public void CaptureMin()
        {
            min = new PS_Data(ps);
        }

        public void CaptureMax()
        {
            max = new PS_Data(ps);
        }
    }
}