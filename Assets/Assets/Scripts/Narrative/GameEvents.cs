using System;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Narrative
{
    [Serializable]
    public enum GameEventTypes
    {
        DAMAGEABLE_DESTROYED,
        ENEMY_START_TRACKING_PLAYER,
        ENEMY_LOSES_PLAYER,
        APPROACH_MAP_BORDER,
        PLAYER_COLLISION_ENTER,
        PLAYER_COLLECTS_ITEM
    }

    public class GameEvents : MonoBehaviour
    {
        public UnityEvent<Labels> DAMAGEABLE_DESTROYED = new();
        public UnityEvent<Labels> ENEMY_START_TRACKING_PLAYER = new();
        public UnityEvent<Labels> ENEMY_LOSES_PLAYER = new();
        public UnityEvent<Labels> APPROACH_MAP_BORDER = new();
        public UnityEvent<Labels> PLAYER_COLLISION_ENTER = new();
        public UnityEvent<Labels> PLAYER_COLLECTS_ITEM = new();

        public static GameEvents C;

        private void Awake()
        {
            C = this;
        }
    }
}