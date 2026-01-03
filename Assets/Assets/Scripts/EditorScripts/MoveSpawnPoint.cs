using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.EditorScripts
{
    [CustomEditor(typeof(LevelInit))]
    public class MoveSpawnPoint : Editor
    {
        private void OnSceneGUI()
        {
            var comp = target.GetComponent<LevelInit>();
            Handles.Label(comp.playerSpawnPoint + Vector3.forward * 2.5f, comp.playerShipConf);
            comp.playerSpawnPoint =
                Handles.FreeMoveHandle(comp.playerSpawnPoint, 1f, Vector3.zero, Handles.RectangleHandleCap);
            comp.playerSpawnPoint.y = 0;
        }
    }
}