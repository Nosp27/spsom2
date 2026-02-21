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
        private PlayerTrigger pt;

        private GhostEffect comp;
        private Vector3 playerDirection;

        private void Start()
        {
            pt = GetComponent<PlayerTrigger>();
            if (Player.Current)
            {
                playerDirection = (Player.Position - transform.position).normalized;
            }
        }

        private void Update()
        {
            Debug.DrawRay(transform.position, playerDirection * 100f, Color.yellow);
            if (!comp && Player.Current && pt.Entered)
            {
                comp = Player.Current.AddComponent<GhostEffect>();
                comp.damagePerSecond = damagePerSecond;
                GameEvents.C.PLAYER_GHOST_ENCOUNTER.Invoke(true);
            }
            else if (comp && !pt.Entered && pt.LastSeenInside + cooldownAfterExit < Time.time)
            {
                GameEvents.C.PLAYER_GHOST_ENCOUNTER.Invoke(false);
                Destroy(comp);
                comp = null;
            }

            if (playerDirection != default)
            {
                var speedByDistance = Mathf.Lerp(
                    Mathf.InverseLerp(20, 50, (Player.Position - transform.position).magnitude),
                    movementSpeed,
                    movementSpeed * 2f
                );
                transform.position += playerDirection * (speedByDistance * Time.deltaTime);

                if (Vector3.Dot(playerDirection, Player.Position - transform.position) < -200)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}