using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Scripts.Configuration
{
    [Serializable]
    public class WeaponConf
    {
        [NonSerialized] public bool inputControlled;

        public bool isBeam = false;
        public int damage = 1;
        public string projectileResource = "Projectiles/SimpleProjectile";
        public float fireRpm = 400;
        public float projectileSpeed = 40f;
        public float range = 120f;
        public float heatLimit = 200f;
        public float heatCooldownRate = 60f;
        public bool autoFire = false;
        public float spreadAngle = 7f;
        public bool alternatingFire = true;
        public float alternationDelay = 0.1f;
        public bool homing;

        private GameObject LoadPrefab(string path)
        {
            return Resources.Load<GameObject>(path);
        }

        private GameObject SetupProjectile(GameObject parent)
        {
            var instance = Object.Instantiate(LoadPrefab(projectileResource), parent.transform);
            instance.layer = inputControlled
                ? LayerMask.NameToLayer("PlayerProjectile")
                : LayerMask.NameToLayer("NonPlayerProjectile");
            var projectile = instance.GetComponent<Projectile>();
            projectile.damageLayers =
                LayerMask.GetMask("Default", "Dynamic", inputControlled ? "Enemy" : "Player");
            projectile.homingLayers =
                LayerMask.GetMask(inputControlled ? "Enemy" : "Player");
            instance.SetActive(false);
            return instance;
        }

        private Transform[] FindFirePoints(GameObject instance)
        {
            var firePointsRoot = instance.transform.Find("firePoints");
            var numFirePoints = firePointsRoot.childCount;
            var firePoints = new Transform[numFirePoints];
            for (int i = 0; i < firePointsRoot.childCount; i++)
            {
                firePoints[i] = firePointsRoot.GetChild(i);
            }

            return firePoints;
        }

        public void SetupShipWeaponLayout(GameObject ship)
        {
            if (isBeam)
            {
                var bwep = ship.AddComponent<ShipBeamWeapon>();
                bwep.inputControlled = inputControlled;
                bwep.Damage = damage;
                bwep.beamPrefab = Resources.Load<GameObject>(projectileResource);
                bwep.Range = range;
            }
            else
            {
                var swl = ship.AddComponent<ShipProjectileWeapon>();
                swl.inputControlled = inputControlled;
                swl.Damage = damage;
                swl.projectilePrefab = SetupProjectile(ship);
                swl.firePoints = FindFirePoints(ship);
                swl.fireRpm = fireRpm;
                swl.projectileSpeed = projectileSpeed;
                swl.Range = range;
                swl.Heat.heatLimit = heatLimit;
                swl.Heat.heatCooldownRate = heatCooldownRate;
                swl.autoFire = autoFire;
                swl.spreadAngle = spreadAngle;
                swl.alternatingFire = alternatingFire;
                swl.alternationDelay = alternationDelay;
                swl.homing = homing;   
            }
        }
    }
}