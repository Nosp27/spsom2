using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scripts.Configuration
{
    public struct Chance
    {
        public string category;
        public float weight;
    }

    public struct LootDropVariant
    {
        public string item;
        public float weight;
    }

    public struct LootCategory
    {
        public string name;
        public LootDropVariant[] possibleDrops;
    }

    [Serializable]
    public class LootConf
    {
        [NonSerialized] public static Dictionary<string, LootDropVariant[]> categories;

        public Chance[] chances;
        public string exactItem;


        public GameObject ChooseLootItem()
        {
            Debug.Break();
            if (!string.IsNullOrEmpty(exactItem))
            {
                return Resources.Load<GameObject>($"Collectables/{exactItem}");
            }
            
            if (chances == null)
            {
                return null;
            }
            
            if (categories == null)
            {
                categories = ConfigOpts.LoadConf<LootCategory[]>("loots")
                    .ToDictionary(k => k.name, k => k.possibleDrops);
            }

            var currentChance = chances[WeightedPick(chances.Select(x => x.weight).ToArray())];
            var possibleDrops = categories[currentChance.category];
            var randomLoot = possibleDrops[WeightedPick(possibleDrops.Select(x => x.weight).ToArray())];
            var item = randomLoot.item;
            if (string.IsNullOrEmpty(item))
            {
                return null;
            }

            return Resources.Load<GameObject>($"Collectables/{item}");
        }

        public int WeightedPick(float[] weights)
        {
            var weightSum = weights.Sum(x => x);
            var randomValue = Random.value * weightSum;

            var cumsum = 0f;
            for (int i = 0; i < weights.Length; i++)
            {
                cumsum += weights[i];
                if (cumsum > randomValue)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}