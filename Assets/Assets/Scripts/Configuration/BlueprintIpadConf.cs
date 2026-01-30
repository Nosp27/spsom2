using System;
using UnityEngine.Serialization;

namespace Assets.Scripts.Configuration
{
    [Serializable]
    public class IpadAttachmentConf
    {
        public string resourcePath;
        public string cellUIName;
        public string preferredHomeUIName;
    }
}