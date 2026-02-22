using System.Linq;
using UnityEngine;

namespace Assets.Scripts
{
    public class Navigation
    {
        public static Vector3 MaybeGetAvoidPoint(Vector3 from, Vector3 to, Vector3 lastIntermediatePosition,
            float radius)
        {
            var intermediatePosition = lastIntermediatePosition;

            if (U.IsClearView(from, to, radius))
            {
                return to;
            }

            if (
                intermediatePosition != default
                && U.IsClearView(intermediatePosition, to, radius)
                && U.IsClearView(from, intermediatePosition, radius)
            )
            {
                return intermediatePosition;
            }

            var avoidPoint = GetAvoidPoint(from, to, radius);

            if (avoidPoint == default)
            {
                // Cannot find a way to avoid
                Debug.LogWarning($"Failed to calculate avoid point");
                return default;
            }

            return avoidPoint;
        }

        private static Vector3 GetAvoidPoint(Vector3 from, Vector3 to, float radius)
        {
            foreach (var distance in new int[] { 20, 40, 60 })
            {
                foreach (var angle in new int[] { 10, 30, 45, 90, -10, -30, -45, -90, 160 })
                {
                    var dir = to - from;
                    var way = (Quaternion.Euler(0, angle, 0) * dir).normalized;
                    var dest = from + way * distance;
                    if (U.IsClearView(from, dest, radius))
                    {
                        return dest;
                    }
                }
            }


            return default;
        }

        public static Vector3 MaintainShipProximity(Vector3 from, Vector3 vel)
        {
            var radius = 35f;
            var mask = LayerMask.GetMask("Enemy", "Player");
            var cols = Physics.OverlapSphere(from, radius, mask);
            
            Vector3 avgVec = Vector3.zero;
            foreach (var c in cols)
            {
                var dir = from - c.transform.parent.position;
                var velMul = Vector3.Dot(dir.normalized, vel.normalized);
                
                if (dir.magnitude > 15 && velMul < 0.4f) // ???
                {
                    continue;
                }
                
                var mul = Mathf.Lerp(8f, 0f, Mathf.Pow(Mathf.Clamp(dir.magnitude, 1, radius) / radius, 2));
                avgVec += dir.normalized * (mul * velMul);
            }

            return avgVec;
        }
    }
}