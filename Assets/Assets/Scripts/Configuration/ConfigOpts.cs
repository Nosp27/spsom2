using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Windows;

namespace Assets.Scripts.Configuration
{
    public class ConfigOpts
    {
        public static string AbsPath(string path)
        {
            var baseDir = Application.persistentDataPath + "/GameStorage/";
            if (!Directory.Exists(baseDir) || !Directory.Exists(baseDir+"Saves/"))
            {
                Directory.CreateDirectory(baseDir);
                Directory.CreateDirectory(baseDir + "Saves/");
            }
            
            return baseDir + path;
        }
        
        public static string LoadConfAsset(string path)
        {
            return Resources.Load<TextAsset>("Configs/" + path).text;
        }
        
        public static string Save<T>(T obj, string path)
        {
            // string j = JsonUtility.ToJson(obj);
            string j = JsonConvert.SerializeObject(obj);
            var abspath = AbsPath(path);
            File.WriteAllBytes(abspath, Encoding.UTF8.GetBytes(j));
            return abspath;
        }
        
        public static string SaveConf<T>(T obj, string path)
        {
            // string j = JsonUtility.ToJson(obj);
            string j = JsonConvert.SerializeObject(obj);
            var abspath = Application.dataPath + "/Assets/Resources/Configs/" + path + ".json";
            File.WriteAllBytes(abspath, Encoding.UTF8.GetBytes(j));
            return abspath;
        }
        
        public static T LoadConf<T>(string path)
        {
            var text = LoadConfAsset(path);
            return JsonConvert.DeserializeObject<T>(text);
        }
        
        public static T Load<T>(string path)
        {
            var abspath = AbsPath(path);
            if (!File.Exists(abspath))
            {
                return default;
            }
            var text = Encoding.UTF8.GetString(File.ReadAllBytes(abspath));
            try
            {
                return JsonConvert.DeserializeObject<T>(text);
            } catch (JsonSerializationException)
            {
                return default;
            }
        }

        public static void Rm(string path)
        {
            var abspath = AbsPath(path);
            
            if (!File.Exists(abspath))
            {
                return;
            }
            
            File.Delete(abspath);
        }
    }
}