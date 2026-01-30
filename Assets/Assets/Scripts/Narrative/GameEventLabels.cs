using System;
using UnityEngine;

namespace Assets.Scripts.Narrative
{
    [Serializable]
    public struct Labels
    {
        public string type;
        public string size;
        public string upgradeResource;

        public static Labels Empty = new();
    }

    public class GameEventLabels : MonoBehaviour
    {
        public Labels labels;

        public static Labels CollectFrom(Component comp)
        {
            var lcomp = comp.GetComponent<GameEventLabels>();
            return lcomp ? lcomp.labels : Labels.Empty;
        }
    }
}