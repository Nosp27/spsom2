using System;
using Assets.Scripts.Narrative;
using Assets.Scripts.UIs;
using Assets.Scripts.Upgrades;
using Unity.AppUI.Core;
using Unity.Behavior;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Scripts.Configuration
{
    [Serializable]
    public class ShipConf : ICloneable
    {
        public string prefabPath;
        public bool inputControlled = false;
        public float viewRange = 100;
        public int health = 100;
        public Labels eventLabels;
        public string weaponConfPath;

        public string aiGraphPath = "";
        public float aiSpotRange = 50;
        public float aiSpotProjection = 0.2f;
        public float aiLoseRange = 100;
        public float aiAttackRange = 30;

        public float mass = 300;
        public bool useAvoidance = true;
        public float navRadius = 3f;
        public bool reduceSpeed = false;
        public float maxSpeed = 12;
        public float acceleration = 1;
        public float deceleration = 2;
        public float rotationSpeed = 2;
        public float lateralDriftCompensation = 0.6f;
        public float drag = 1;
        public float tiltAmount = 1.5f;
        public float maxTiltAngle = 30;

        public float viewAllRange = 15;
        public float viewAngle = 90;

        public bool sonarWaves = true;
        public string sonarWaveResource = "UIs/SonarWave";
        public float sonarWavesInterval = 5f;
        public float sonarWavesJitter = 3f;
        public float sonarWaveRadius = 17f;
        public float sonarWaveDuration = 1.2f;
        public float sonarWaveHideDelay = 3;
        public int sonarWaveWidth = 3;

        public bool useWavePush = true;
        public float shockPushDistance = 8f;
        public float shockPushVelo = 10.5f;
        public LootConf loot;
        
        public object Clone()
        {
            var result = MemberwiseClone();
            return result;
        }

        private GameObject LoadPrefab(string path)
        {
            return Resources.Load<GameObject>(path);
        }

        void SetupRigidbody(GameObject instance)
        {
            var rb = instance.AddComponent<Rigidbody>();
            rb.mass = mass;
            rb.useGravity = false;
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX |
                             RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationY;
            rb.linearDamping = drag;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        void SetupShipDetector(GameObject instance)
        {
            var sd = instance.AddComponent<ShipDetector>();
            sd.MinForwardProjection = aiSpotProjection;
            sd.SpotDistanceThreshold = aiSpotRange;
            sd.LoseDistanceThreshold = aiLoseRange;
        }

        void SetupShipWeaponLayout(GameObject instance)
        {
            if (weaponConfPath == null)
            {
                return;
            }

            var weaponConf = ConfigOpts.LoadConf<WeaponConf>(weaponConfPath);
            weaponConf.inputControlled = inputControlled;
            weaponConf.SetupShipWeaponLayout(instance);
        }

        void SetupShipMovement(GameObject instance)
        {
            var sm = instance.AddComponent<ShipMovement>();
            sm.inputControlled = inputControlled;
            sm.useAvoidance = useAvoidance;
            sm.navRadius = navRadius;
            sm.reduceSpeed = inputControlled ? false : reduceSpeed;
            sm.maxSpeed = maxSpeed;
            sm.acceleration = acceleration;
            sm.deceleration = deceleration;
            sm.rotationSpeed = rotationSpeed;
            sm.lateralDriftCompensation = lateralDriftCompensation;
            sm.tiltAmount = tiltAmount;
            sm.maxTiltAngle = maxTiltAngle;

            sm.mesh = instance.transform.Find("mesh").gameObject;
            sm.engineParticles = instance.transform.Find("engineParticles").GetComponentsInChildren<ParticleSystem>();
        }

        private void SetupVisibilityController(GameObject instance)
        {
            var vis = instance.AddComponent<VisibilityController>();
            vis.viewRange = viewRange;
            vis.viewAllRange = viewAllRange;
            vis.playerControlled = inputControlled;
            vis.viewAngle = viewAngle;
            vis.obstacleMask = LayerMask.GetMask("Default");
        }

        private void SetupDamageable(GameObject instance)
        {
            var dam = instance.AddComponent<Damageable>();
            dam.initialHealth = health;
            dam.currentHealth = health;
            dam.dmgEffect = instance.transform.Find("dmgEffect")?.GetComponent<ParticleSystem>();
            dam.deathEffectInstance = instance.transform.Find("deathEffect")?.gameObject;
        }

        private void SetupGameEventLabels(GameObject instance)
        {
            var gel = instance.AddComponent<GameEventLabels>();
            gel.labels = eventLabels;
        }

        private void SetupHidable(GameObject instance)
        {
            instance.AddComponent<ColorChange>();
            var h = instance.AddComponent<Hideable>();
            h.controlColor = true;
            h.pinnable = true;
            h.SetVisible(false);
        }

        private void SetupEmitSonarWave(GameObject instance)
        {
            var sw = instance.AddComponent<EmitSonarWaves>();
            sw.sonarWavePrefab = LoadPrefab(sonarWaveResource);
            sw.interval = sonarWavesInterval;
            sw.jitter = sonarWavesJitter;
            sw.radius = sonarWaveRadius;
            sw.duration = sonarWaveDuration;
            sw.hideDelay = sonarWaveHideDelay;
            sw.width = sonarWaveWidth;
        }
        
        private void SetupAIGraph(GameObject instance)
        {
            var graph = Resources.Load<BehaviorGraph>(aiGraphPath);
            var ai = instance.AddComponent<BehaviorGraphAgent>();
            ai.Graph = graph;
            ai.Init();
            
            foreach (var bv in ai.Graph.BlackboardReference.Blackboard.Variables)
            {
                Optional<float> value = bv.Name.ToLower() switch
                {
                    "spotrange" => aiSpotRange,
                    "loserange" => aiLoseRange,
                    "attackrange" => aiAttackRange,
                    _ => Optional<float>.none,
                };
                if (!value.IsSet)
                {
                    continue;
                }

                ai.Graph.BlackboardReference.SetVariableValue(bv.Name, value.Value);
            }

            instance.AddComponent<DrawBlackboardGizmos>();
        }

        private void SetupLayers(GameObject instance)
        {
            var layer = inputControlled ? LayerMask.NameToLayer("Player") : LayerMask.NameToLayer("Enemy");
            foreach (var tr in instance.GetComponentsInChildren<Transform>())
            {
                tr.gameObject.layer = layer;
            }
        }

        private void SetupLoot(GameObject instance)
        {
            if (loot == null)
            {
                return;
            }

            var lootItemPrefab = loot.ChooseLootItem();
            if (!lootItemPrefab)
            {
                Debug.LogWarning($"Failed to find loot item prefab for {prefabPath}");
                return;
            }

            var lootdropcomp = instance.AddComponent<DropLoot>();
            lootdropcomp.lootPrefab = lootItemPrefab;
        }

        private void SetupWavePush(GameObject instance)
        {
            var comp = instance.AddComponent<ShockWavePush>();
            comp.accelleration = shockPushVelo;
            comp.threshold = shockPushDistance;
        }

        private void AssignUpgradeParams()
        {
            var atts = ConfigOpts.Load<IpadAttachmentConf[]>(InventoryDragManager.savePath);
            foreach (var att in atts)
            {
                var upgPrefab = LoadPrefab(att.resourcePath);
                var acp = upgPrefab.GetComponent<AssignConfParam>();
                if (acp)
                {
                    acp.Apply(this);
                }
            }
        }
        
        private void AttachUpgrades(GameObject instance)
        {
            var atts = ConfigOpts.Load<IpadAttachmentConf[]>(InventoryDragManager.savePath);
            foreach (var att in atts)
            {
                var upgPrefab = LoadPrefab(att.resourcePath);
                if (upgPrefab.GetComponent<AssignConfParam>())
                {
                    continue;
                }
                Object.Instantiate(upgPrefab, instance.transform);
            }
        }
        
        // ReSharper disable Unity.PerformanceAnalysis
        public GameObject Build(Transform parent=null, Vector3 position=default, Quaternion rotation=default, bool enableAI = true)
        {
            if (inputControlled)
            {
                AssignUpgradeParams();
            }
            
            var prefab = LoadPrefab(prefabPath);
            GameObject instance;
            if (parent == null && position == default && rotation == default)
            {
                instance = Object.Instantiate(prefab);
            }
            else
            {
                instance = Object.Instantiate(prefab, position, rotation, parent);
            }

            SetupLayers(instance);
            SetupRigidbody(instance);
            SetupShipWeaponLayout(instance);
            SetupShipMovement(instance);
            SetupVisibilityController(instance);
            SetupDamageable(instance);
            SetupGameEventLabels(instance);

            if (inputControlled)
            {
                instance.AddComponent<CollisionPushout>();
                Player.Current = instance;
                AttachUpgrades(instance);
            }
            else
            {
                SetupShipDetector(instance);
                if (useWavePush)
                {
                    SetupWavePush(instance);
                }
                SetupHidable(instance);

                if (sonarWaves)
                {
                    SetupEmitSonarWave(instance);
                }

                if (aiGraphPath.Length > 0 && enableAI)
                {
                    SetupAIGraph(instance);
                }
                SetupLoot(instance);
            }

            return instance;
        }
    }
}