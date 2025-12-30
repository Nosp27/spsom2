using UnityEngine;

namespace Assets.Scripts
{
    public class Player
    {
        public static GameObject Current;
        public static Vector3 Position => Current.transform.position;
    }
}