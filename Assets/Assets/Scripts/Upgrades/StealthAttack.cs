namespace Assets.Scripts.Upgrades
{
    public class StealthAttack : BaseShipUpgrade
    {
        private IWeapon comp;
        private int increment;
        private bool applied;

        private void Start()
        {
            comp = GetComponentInParent<IWeapon>();
            increment = comp.Damage;
        }

        private void Update()
        {
            bool cond = ShipDetector.NowTracking == 0;
            if (!applied && cond)
            {
                applied = true;
                comp.Damage += increment;
            }
            else if (applied && !cond)
            {
                applied = false;
                comp.Damage -= increment;
            }
        }
    }
}
