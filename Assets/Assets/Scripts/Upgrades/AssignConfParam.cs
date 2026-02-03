using Assets.Scripts.Configuration;
using UnityEngine;

namespace Assets.Scripts.Upgrades
{
    public abstract class BaseShipUpgrade : MonoBehaviour
    {
        public GameObject UIPrefabRef;
    }
    
    public class AssignConfParam : BaseShipUpgrade
    {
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
