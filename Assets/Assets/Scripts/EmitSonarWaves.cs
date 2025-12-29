using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class EmitSonarWaves : MonoBehaviour
{
    public GameObject sonarWavePrefab;
    public float interval;
    public float jitter;
    public float radius;
    public float duration;
    public float hideDelay;
    public int width;
    private Hideable h;
    private float nextSpawnTime;
    private float lastVisibleAt;
    
    private static readonly int WaveWidth = Shader.PropertyToID("_waveWidth");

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
            SpawnSonarWave(transform.position);
        }
        else if (h.isVisible)
        {
            lastVisibleAt = Time.time;
        }
    }
    
    public void SpawnSonarWave(Vector3 position)
    {
        var circle = Instantiate(sonarWavePrefab, position, Quaternion.identity).GetComponent<MeshRenderer>();
        circle.material.SetFloat(WaveWidth, width);
        Destroy(circle.gameObject, duration + 0.1f);
        circle.transform.DOScale( 2 * radius * circle.transform.localScale, duration);
        circle.material.DOFade(0, duration);
    }
}