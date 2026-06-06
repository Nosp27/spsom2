using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class ItBend : MonoBehaviour
    {
        public bool on;
        public float radius = 35f;
        public float lowAngle = 5;
        public float highAngle = 15;
        public float vibrationFreq = 5;
        public float vibrationAmp = 1;
        
        public List<(Transform, Quaternion, int)> links;
        public Transform target;
        
        public LayerMask lm;
        private float vibrOffset;

        private void Start()
        {
            vibrOffset = Random.Range(0, 100);
            lm = LayerMask.GetMask("Player");
            links = new List<(Transform, Quaternion, int)>();
            
            var q = new Queue<(Transform, int)>();
            q.Enqueue((transform, 0));
            int maxD = 0;
            while (q.Count > 0)
            {
                var (el, d) = q.Dequeue();
                links.Add((el, el.rotation, d));
                for (int i = 0; i < el.childCount; i++)
                {
                    if (d + 1 > maxD)
                    {
                        maxD = d + 1;
                    }

                    q.Enqueue((el.GetChild(i), d + 1));
                }
            }
        }

        public void Update()
        {
            on = Physics.CheckSphere(transform.position, radius, lm);
            if (!on)
                return;
            
            var vec = (transform.position - target.position);
            vec.y = 0;
            vec = vec.normalized;
            
            var dist = Vector3.Distance(transform.position, target.position);
            var perp = Vector3.Cross(vec, Vector3.up);

            var mul = 1 - Mathf.Clamp01(dist / radius);
            var ang = Mathf.Lerp(0, highAngle, mul);
            ang += ApplyVibrationAngle(mul);
            foreach (var (t,q,l) in links)
            {
                if (l > 0)
                {
                    t.rotation = Quaternion.AngleAxis(-ang * l, perp) * q;
                }
            }
        }

        private float ApplyVibrationAngle(float mul)
        {
            var amp = mul * vibrationAmp;

            var value = (Mathf.Sin(vibrOffset + Time.time * vibrationFreq) + 1) / 2 * amp;
            return value;
        }
    }
}