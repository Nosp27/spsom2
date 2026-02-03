using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.AI
{
    public class EnemyTurretAI : MonoBehaviour
    {
        [SerializeField] private Transform movingPart;
        private ShipWeaponLayout wep;

        private void Start()
        {
            wep = GetComponent<ShipWeaponLayout>();
        }

        private void Update()
        {
            var from = transform.position;
            var to = Player.Position;
            if (U.IsClearViewRay(from, to) && Vector3.Distance(from, to) < wep.range)
            {
                wep.SetAimTarget(to);
                wep.Fire();
                if (movingPart)
                {
                    movingPart.DOLookAt(to, 0.3f);
                }
            }
        }
    }
}