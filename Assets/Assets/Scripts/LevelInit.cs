using System;
using System.Linq;
using Assets.Scripts.Configuration;
using Assets.Scripts.Narrative;
using Unity.Behavior;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

namespace Assets.Scripts
{
    public class LevelInit : MonoBehaviour
    {
        public string playerShipConf;
        public Vector3 playerSpawnPoint;

        private CursorController cursorController;
        private GameObject playerShip;
        private VisibilityField vf;
        private CinemachineCamera vcam;
        private Volume deathVolume;
        private PlayerStatsUI playerUI;

        private void Awake()
        {
            GameEvents.Init();
        }

        private void Start()
        {
            Application.targetFrameRate = 60;
            // Spawn player
            cursorController = gameObject.AddComponent<CursorController>();
            cursorController.enableFlightActionsOnAwake = true;

            // Upgrades
            /*
            var mainCam = Camera.main;
            var ipad = Instantiate(Resources.Load<GameObject>("UIs/UpgradeIpad"), mainCam.transform);
            ipad.transform.localPosition = new Vector3(0, -15, 30);
            ipad.transform.LookAt(ipad.transform.position - mainCam.transform.forward, mainCam.transform.up);
            await ipad.GetComponent<InventoryDragManager>().RunInteractive(new []{"Progression/U_HP_ADD_MID", "Progression/U_WEP_CANNON"});
            Destroy(ipad);
            */

            var _shipConf = ConfigOpts.LoadConf<ShipConf>(playerShipConf);
            playerShip = _shipConf.Build();
            playerShip.transform.position = playerSpawnPoint;
            playerShip.GetComponent<Damageable>().onKilled.AddListener(OnPlayerDie);
            playerShip.GetComponent<ShipMovement>().ToggleShipEngines(true);
            playerShip.GetComponent<Rigidbody>().linearVelocity = playerShip.transform.forward * 3f;
            vf = Instantiate(Resources.Load<VisibilityField>("Level/VisibilityField"));
            vf.controller = playerShip.GetComponent<VisibilityController>();
            
            
            // Camera
            vcam = FindFirstObjectByType<CinemachineCamera>();
            vcam.Target.LookAtTarget = playerShip.transform;
            vcam.Target.TrackingTarget = playerShip.transform;

            // Effects
            Instantiate(Resources.Load<Volume>("Level/Global Volume"), transform);
            deathVolume = Instantiate(Resources.Load<Volume>("Level/Death Volume"), transform);
            var ef = gameObject.AddComponent<EffectsController>();
            ef.deathVolume = deathVolume;
            
            // UIs
            if (!FindFirstObjectByType<EventSystem>())
            {
                Instantiate(Resources.Load<GameObject>("Level/EventSystem"), transform);
            }
            var ui = Instantiate(Resources.Load<GameObject>("UIs/UI"), transform);
            playerUI = ui.GetComponent<UIController>().PlayerStatsUI;
            var worldHUD = Instantiate(Resources.Load<GameObject>("UIs/WorldHUD"), playerShip.transform);
            playerUI.LinkPlayer(playerShip);
            playerUI.LinkWorldHUD(worldHUD);
            
            // Enemy ships
            foreach (var sp in FindObjectsByType<EnemySpawnPoint>(FindObjectsSortMode.None))
            {
                var enemyShip = ConfigOpts.LoadConf<ShipConf>(sp.shipConf).Build();
                enemyShip.transform.position = sp.transform.position;
                var val = sp.patrolPoints.Select(x => x.point).ToList();
                enemyShip.GetComponent<BehaviorGraphAgent>().Graph.BlackboardReference
                    .SetVariableValue("PatrolPoints", val);
            }
        }

        void OnPlayerDie()
        {
            UIController.ShowGameoverWindow();
            playerUI.gameObject.SetActive(false);
            vf.gameObject.SetActive(false);
            EffectsController.GameoverEffect();
        }
    }
}