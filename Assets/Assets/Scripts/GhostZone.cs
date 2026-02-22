using UnityEngine;
using Random = UnityEngine.Random;


namespace Assets.Scripts
{
    public class GhostZone : MonoBehaviour
    {
        [SerializeField] private float ghostsPerSecond = 0.2f;
        [SerializeField] private float ghostDistance = 50;
        [SerializeField] private bool overBack;
        private PlayerTrigger pt;
        private float lastGhostSpawnedAt;
        private GameObject[] ghostPrefabs;

        private void Start()
        {
            pt = GetComponent<PlayerTrigger>();
            ghostPrefabs = Resources.LoadAll<GameObject>("Ghosts");
        }


        private void Update()
        {
            if (!Player.Current)
                return;
            
            Debug.DrawLine(Vector3.zero, Player.Position);
            var delay = 1f / ghostsPerSecond;
            if (pt.Entered && lastGhostSpawnedAt + delay < Time.time)
            {
                lastGhostSpawnedAt = Time.time;
                if (overBack)
                {
                    SpawnGhostOverBack();
                }
                else
                {
                    SpawnGhostFar();
                }
            }
        }

        private void SpawnGhostFar()
        {
            var rand = Random.insideUnitSphere;
            rand.y = 0;
            rand = rand.normalized;
            var pos = Player.Position + rand * ghostDistance;
            pos.y = 0;
            Instantiate(ghostPrefabs[Random.Range(0, ghostPrefabs.Length)], pos, Quaternion.identity);
        }

        private void SpawnGhostOverBack()
        {
            var pos =
                Player.Position
                + (Player.Position - CursorController.CurrentMousePosition).normalized
                * ghostDistance;
            pos.y = 0;
            Instantiate(ghostPrefabs[Random.Range(0, ghostPrefabs.Length)], pos, Quaternion.identity);
        }
    }
}