namespace Assets.Scripts.Upgrades
{
    public class StealthAttack : BaseShipUpgrade
    {
        private ShipWeaponLayout comp;
        private int increment;
        private bool applied;

        private void Start()
        {
            comp = GetComponentInParent<ShipWeaponLayout>();
            increment = comp.damage;
        }

        private void Update()
        {
            bool cond = ShipDetector.NowTracking == 0;
            if (!applied && cond)
            {
                applied = true;
                comp.damage += increment;
            }
            else if (applied && !cond)
            {
                applied = false;
                comp.damage -= increment;
            }
        }
    }
}
