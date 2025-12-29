using UnityEngine;

namespace Assets.Scripts
{
    public class Navigation
    {
        public static Vector3 MaybeGetAvoidPoint(Vector3 from, Vector3 to, Vector3 lastIntermediatePosition, float radius)
        {
            var intermediatePosition = lastIntermediatePosition;

            if (Freeway(from, to, radius))
            {
                return to;
            }

            if (intermediatePosition != default && Freeway(intermediatePosition, to, radius) && Freeway(from, intermediatePosition, radius))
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

        private static bool Freeway(Vector3 from, Vector3 to, float radius)
        {
            var distance = (to - from).magnitude;
            RaycastHit hit;
            bool obstacle = Physics.SphereCast(
                from,
                radius,
                to - from,
                out hit,
                distance,
                LayerMask.GetMask("Default"),
                QueryTriggerInteraction.Ignore
            );
            if (hit.collider)
            {
                Debug.DrawLine(from, to, Color.blue);
                Debug.DrawLine(from, hit.point, Color.red);
            }
            else
            {
                Debug.DrawLine(from, to, Color.green);
            }

            return !obstacle;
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
                    if (Freeway(from, dest, radius))
                    {
                        return dest;
                    }
                }
            }


            return default;
        }
    }
}