using Assets.Scripts.Configuration;
using UnityEngine;

namespace Assets.Scripts.Upgrades
{
    public abstract class BaseShipUpgrade : MonoBehaviour
    {
        public GameObject UIPrefabRef;
        public virtual bool ApplyToConf => false;
    }
    
    public class AssignConfParam : BaseShipUpgrade
    {
        public override bool ApplyToConf => true;
        public string weaponResource;

        public void Apply(ShipConf c)
        {
            if (!string.IsNullOrEmpty(weaponResource))
            {
                c.weaponConfPath = weaponResource;
            }
        }
    }
}
