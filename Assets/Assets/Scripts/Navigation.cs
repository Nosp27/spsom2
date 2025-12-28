using UnityEngine;

namespace Assets.Scripts
{
    public class Navigation
    {
        public static Vector3 MaybeGetAvoidPoint(Vector3 from, Vector3 to, Vector3 lastIntermediatePosition)
        {
            var intermediatePosition = lastIntermediatePosition;

            if (Freeway(from, to))
            {
                return to;
            }

            if (intermediatePosition != default && Freeway(intermediatePosition, to) && Freeway(from, intermediatePosition))
            {
                return intermediatePosition;
            }

            var avoidPoint = GetAvoidPoint(from, to);

            if (avoidPoint == default)
            {
                // Cannot find a way to avoid
                return default;
            }

            return avoidPoint;
        }

        private static bool Freeway(Vector3 from, Vector3 to)
        {
            var distance = (to - from).magnitude;
            RaycastHit hit;
            bool obstacle = Physics.SphereCast(
                from,
                3f,
                to - from,
                out hit,
                distance,
                LayerMask.GetMask("Default")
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

        private static Vector3 GetAvoidPoint(Vector3 from, Vector3 to)
        {
            foreach (var distance in new int[] { 20, 40, 60 })
            {
                foreach (var angle in new int[] { 10, 30, 45, 90, -10, -30, -45, -90 })
                {
                    var dir = to - from;
                    var way = (Quaternion.Euler(0, angle, 0) * dir).normalized;
                    var dest = from + way * distance;
                    if (Freeway(from, dest))
                    {
                        return dest;
                    }
                }
            }


            return default;
        }
    }
}