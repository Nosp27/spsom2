using UnityEngine;

namespace Assets.Scripts.Upgrades
{
    public enum StatsBonusType
    {
        HP_ADD,
        DMG_ADD,
        AGILITY_ADD,
    }
    
    public class StatsBonus : BaseShipUpgrade
    {
        [SerializeField] private StatsBonusType type;
        [SerializeField] private float value;

        private void OnEnable()
        {
            var ship = transform.parent;
            var hp = ship.GetComponent<Damageable>();
            var wep = ship.GetComponent<ShipWeaponLayout>();
            var mov = ship.GetComponent<ShipMovement>();
            
            switch (type)
            {
                case StatsBonusType.HP_ADD:
                    hp.initialHealth += (int)value;
                    hp.currentHealth += (int)value;
                    break;
                case StatsBonusType.DMG_ADD:
                    wep.damage += (int)value;
                    break;
                case StatsBonusType.AGILITY_ADD:
                    mov.maxSpeed += value;
                    mov.lateralDriftCompensation = Mathf.Clamp01(mov.lateralDriftCompensation + 0.15f);
                    break;
            }
        }
    }
}
