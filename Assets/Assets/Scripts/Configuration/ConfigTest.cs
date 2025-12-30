using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Configuration
{
    public class ConfigTest : MonoBehaviour
    {
        [SerializeField] private string conf = "sample_ship";
        [SerializeField] private string econf = "enemy_ship";
        
        [ContextMenu("Serialize sample ship conf")]
        private void SerializeSampleShipConf()
        {
            ConfigOpts.SaveConf(new ShipConf(), "sample_ship");
        }
        
        [ContextMenu("Serialize sample weapon conf")]
        private void SerializeSampleWeaponConf()
        {
            ConfigOpts.SaveConf(new WeaponConf(), "sample_weapon");
        }
        
        private void Update()
        {
            if (Keyboard.current.bKey.wasPressedThisFrame)
            {
                ConfigOpts.LoadConf<ShipConf>(conf).Build();
            }
            
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                ConfigOpts.LoadConf<ShipConf>(econf).Build();
            }
        }
    }
}