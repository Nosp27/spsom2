using System;

namespace Assets.Scripts.Configuration
{
    [Serializable]
    public class ResourceAmount
    {
        public int scrap;
        public int energy;

        public void Add(ResourceAmount ra)
        {
            scrap += ra.scrap;
            energy += ra.energy;
        }

        public void Spend(ResourceAmount ra)
        {
            scrap -= ra.scrap;
            energy -= ra.energy;
        }
    }
}