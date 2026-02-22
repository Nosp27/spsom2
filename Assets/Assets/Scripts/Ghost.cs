using System.Collections.Generic;
using Assets.Scripts.Narrative;
using Assets.Scripts.Upgrades;
using UnityEngine;

namespace Assets.Scripts
{
    public class Ghost : MonoBehaviour
    {
        public float damagePerSecond = 1f;
        public float cooldownAfterExit = 1f;
        public float movementSpeed = 3f;
        public float avoidanceRadius = 30f;
        public float avoidanceFactor = .2f;
        
        private PlayerTrigger pt;

        private GhostEffect comp;
        private Vector3 playerDirection;
        private Hideable h;
        private Damageable dam;

        private void Start()
        {
            pt = GetComponent<PlayerTrigger>();
            h = GetComponent<Hideable>();
            if (Player.Current)
            {
                playerDirection = (Player.Position - transform.position).normalized;
            }
        }

        private void Update()
        {
            Debug.DrawRay(transform.position, playerDirection * 100f, Color.yellow);
            if (Player.Current && pt.Entered && (!h || h.isRendered))
            {
                if (dam)
                {
                    dam.TakeContinuousDamage(damagePerSecond * Time.deltaTime);
                }

                if (!dam)
                {
                    dam = Player.Current.GetComponent<Damageable>();
                }
                
                if (!comp && !Player.Current.GetComponent<GhostEffect>())
                {
                    comp = Player.Current.AddComponent<GhostEffect>();
                    comp.damagePerSecond = damagePerSecond;
                    GameEvents.C.PLAYER_GHOST_ENCOUNTER.Invoke(true);
                }
            }
            else if (comp && !pt.Entered && pt.LastSeenInside + cooldownAfterExit < Time.time)
            {
                GameEvents.C.PLAYER_GHOST_ENCOUNTER.Invoke(false);
                Destroy(comp);
                comp = null;
                dam = null;
            }

            if (playerDirection != default)
            {
                var speedByDistance = Mathf.Lerp(
                    Mathf.InverseLerp(20, 50, (Player.Position - transform.position).magnitude),
                    movementSpeed,
                    movementSpeed * 2f
                );
                var avoidedDirection = (playerDirection + AvoidOtherGhosts()).normalized;
                transform.position += avoidedDirection * (speedByDistance * Time.deltaTime);

                if (Vector3.Dot(playerDirection, Player.Position - transform.position) < -200)
                {
                    Destroy(gameObject);
                }
            }
        }

        Vector3 AvoidOtherGhosts()
        {
            var cols = Physics.OverlapSphere(
                transform.position,
                avoidanceRadius,
                LayerMask.GetMask("Enemy"),
                QueryTriggerInteraction.Collide
            );

            Vector3 avoidVec = default;
            float ghostsNear = 0;
            foreach (var c in cols)
            {
                if (!c.GetComponent<Ghost>() && c.transform == transform)
                {
                    continue;
                }

                ghostsNear += 1;
                var vec = transform.position - c.transform.position;
                vec.y = 0;
                if (vec.magnitude > 1)
                {
                    vec /= vec.sqrMagnitude;
                }
                avoidVec += vec;
            }
            
            var ret = (avoidVec / ghostsNear).normalized * avoidanceFactor;
            Debug.DrawRay(transform.position, ret.normalized * 100, Color.blue);
            return ret;
        }
    }
}