using System;
using UnityEngine;

namespace Assets.Scripts.Configuration
{
    [Serializable]
    public class Effect
    {
        public string field;
        public float add = 0;
    }

    [Serializable]
    public class UpgradeConf
    {
        public static UpgradeConf[] AllUpgrades = ConfigOpts.LoadConf<UpgradeConf[]>("upgrades");
        public string name;
        public string description;
        public string uiSpriteResource;
        public Effect[] effects;

        private Sprite _uiSpriteCached;

        public Sprite UISprite()
        {
            if (!_uiSpriteCached && !string.IsNullOrEmpty(uiSpriteResource))
            {
                _uiSpriteCached = Resources.Load<Sprite>(uiSpriteResource);
            }

            return _uiSpriteCached;
        }
    }
}