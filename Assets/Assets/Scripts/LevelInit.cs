using System.Linq;
using Assets.Scripts.Configuration;
using Unity.Behavior;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Assets.Scripts
{
    public class LevelInit : MonoBehaviour
    {
        public string playerShipConf;
        public Vector3 playerSpawnPoint;
        
        private void Start()
        {
            // Spawn player
            var cursorController = gameObject.AddComponent<CursorController>();
            cursorController.enableFlightActionsOnAwake = true;
            var playerShip = ConfigOpts.LoadConf<ShipConf>(playerShipConf).Build();
            playerShip.transform.position = playerSpawnPoint;
            var vf = Instantiate(Resources.Load<VisibilityField>("Level/VisibilityField"));
            vf.controller = playerShip.GetComponent<VisibilityController>();
            
            // Camera
            var vcam = FindFirstObjectByType<CinemachineCamera>();
            vcam.Target.LookAtTarget = playerShip.transform;
            vcam.Target.TrackingTarget = playerShip.transform;

            // Effects
            Instantiate(Resources.Load<Volume>("Level/Global Volume"), transform);
            var deathVolume = Instantiate(Resources.Load<Volume>("Level/Death Volume"), transform);
            var ef = gameObject.AddComponent<EffectsController>();
            ef.deathVolume = deathVolume;
            
            // Events
            gameObject.AddComponent<GameEvents>();
            
            // UIs
            if (!FindFirstObjectByType<EventSystem>())
            {
                Instantiate(Resources.Load<GameObject>("Level/EventSystem"), transform);
            }
            var ui = Instantiate(Resources.Load<GameObject>("UIs/UI"), transform);
            var playerUI = Instantiate(Resources.Load<PlayerStatsUI>("UIs/PlayerUI"), ui.transform);
            var worldHUD = Instantiate(Resources.Load<GameObject>("UIs/WorldHUD"), playerShip.transform);
            playerUI.LinkEye(worldHUD.transform.Find("Canvas/eye_image").GetComponent<Image>());
            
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
    }
}