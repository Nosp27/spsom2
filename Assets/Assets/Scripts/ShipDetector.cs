using System;
using System.Collections.Generic;
using Assets.Scripts.Narrative;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts
{
    public class ShipDetector : MonoBehaviour
    {
        public float MinForwardProjection;
        public float SpotDistanceThreshold;
        public float LoseDistanceThreshold;

        private Damageable damageable;

        public bool HasViewOnTarget { get; private set; }
        private static HashSet<ShipDetector> nowTrackingSet = new();
        public static int NowTracking => nowTrackingSet.Count;

        private float lastPlayerCollision = 0;

        private void Start()
        {
            damageable = GetComponent<Damageable>();
        }

        private void Update()
        {
            var newHasViewOnTarget = UpdateViewOnTarget();
            if (!HasViewOnTarget && newHasViewOnTarget)
            {
                nowTrackingSet.Add(this);
                GameEvents.C?.ENEMY_START_TRACKING_PLAYER.Invoke(GameEventLabels.CollectFrom(this));
            }
            else if (HasViewOnTarget && !newHasViewOnTarget)
            {
                nowTrackingSet.Remove(this);
                GameEvents.C?.ENEMY_LOSES_PLAYER.Invoke(GameEventLabels.CollectFrom(this));
            }

            HasViewOnTarget = newHasViewOnTarget;
            
            if (Keyboard.current.bKey.wasPressedThisFrame)
                Debug.Break();
        }

        private void OnDestroy()
        {
            if (HasViewOnTarget)
            {
                HasViewOnTarget = false;
                nowTrackingSet.Remove(this);
                GameEvents.C?.ENEMY_LOSES_PLAYER.Invoke(GameEventLabels.CollectFrom(this));
            }
        }

        private bool UpdateViewOnTarget()
        {
            var player = Player.Current;
            if (!player)
            {
                return false;
            }

            if (lastPlayerCollision > 0 && Time.time - lastPlayerCollision < 2f)
            {
                return true;
            }

            var playerPosition = player.transform.position;
            var selfPosition = transform.position;

            var proj = Vector3.Dot((playerPosition - selfPosition).normalized, transform.forward);
            var distance = Vector3.Distance(playerPosition, selfPosition);
            var canSee = U.IsClearViewRay(selfPosition, playerPosition);

            if (distance < LoseDistanceThreshold && damageable.BeenHitRecently(3))
            {
                return true;
            }

            if (
                proj >= MinForwardProjection
                && (distance < SpotDistanceThreshold || HasViewOnTarget && distance < LoseDistanceThreshold)
                && canSee
            )
            {
                return true;
            }

            return false;
        }

        private void OnCollisionEnter(Collision other)
        {
            if (U.FitsMask(other.gameObject, LayerMask.GetMask("Player")))
            {
                lastPlayerCollision = Time.time;
            }
        }
    }
}