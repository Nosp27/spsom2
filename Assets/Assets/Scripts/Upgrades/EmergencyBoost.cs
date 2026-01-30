namespace Assets.Scripts.Upgrades
{
    public class EmergencyBoost : BaseShipUpgrade
    {
        private ShipMovement comp;
        private float increment;
        private bool applied;
        
        private void Start()
        {
            comp = GetComponentInParent<ShipMovement>();
            increment = comp.maxSpeed / 2;
        }

        private void Update()
        {
            bool cond = ShipDetector.NowTracking > 1;
            if (!applied && cond)
            {
                applied = true;
                comp.maxSpeed += increment;
            }
            else if (applied && !cond)
            {
                applied = false;
                comp.maxSpeed -= increment;
            }
        }
    }
}
