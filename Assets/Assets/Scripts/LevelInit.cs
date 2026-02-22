using Assets.Scripts.Configuration;
using Assets.Scripts.Narrative;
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
        public bool generateMap;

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
            // Spawn cell map
            if (generateMap)
            {
                var map = new GameObject("Cell Map").AddComponent<CellMap>();
                // map.globalSeed = 0;
            }
            else
            {
                foreach (var sp in FindObjectsByType<EnemySpawnPoint>(FindObjectsSortMode.None))
                {
                    sp.Spawn(null);
                }
            }
            
            // Spawn player
            cursorController = gameObject.AddComponent<CursorController>();
            cursorController.enableFlightActionsOnAwake = true;
            Cursor.visible = false;
            Instantiate(Resources.Load<GameObject>("UIs/Crosshair"));

            var _shipConf = ConfigOpts.LoadConf<ShipConf>(playerShipConf);
            playerShip = _shipConf.Build(position: playerSpawnPoint);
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