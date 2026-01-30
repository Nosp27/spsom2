using System;
using Assets.Scripts.UIs;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Configuration
{
    public class ConfigTest : MonoBehaviour
    {
        [SerializeField] private string conf = "ship_sample";
        [SerializeField] private string econf = "ship_enemy";
        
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

        private async void Start()
        {
            for (;;)
            {
                await UniTask.Yield();
                if (Keyboard.current.uKey.wasPressedThisFrame)
                {
                    var obj = Instantiate(Resources.Load<GameObject>("UIs/UpgradeIpad")).GetComponent<InventoryDragManager>();
                    obj.transform.position = new Vector3(0, -60, 10);
                    obj.transform.DOMove(new Vector3(0, -15, 10), 0.1f);
                    var ups = await obj.RunInteractive(new[]{"Progression/U_HP_ADD_MID"});
                    Destroy(obj.gameObject);
                }
            }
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