using UnityEngine;
using Random = UnityEngine.Random;

public class EmitSonarWaves : MonoBehaviour
{
    [SerializeField] private float interval = 3f;
    [SerializeField] private float jitter = 5f;
    [SerializeField] private float radius = 17f;
    [SerializeField] private float duration = 1.2f;
    [SerializeField] private float hideDelay = 3;
    [SerializeField] private int width = 3;
    private Hideable h;
    private float nextSpawnTime;
    private float lastVisibleAt;

    private void Start()
    {
        lastVisibleAt = Time.time;
        h = GetComponent<Hideable>();
    }

    private void Update()
    {
        if (!h.isRendered && (nextSpawnTime == 0 || Time.time > nextSpawnTime) &&
            (Time.time > lastVisibleAt + hideDelay))
        {
            nextSpawnTime = Time.time + interval + Random.value * jitter;
            EffectsController.SpawnSonarWave(transform.position, radius, duration, width);
        }
        else if (h.isVisible)
        {
            lastVisibleAt = Time.time;
        }
    }
}