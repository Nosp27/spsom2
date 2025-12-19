using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

public class EffectsController : MonoBehaviour
{
    private static EffectsController C;
    [SerializeField] private Volume deathVolume;
    [SerializeField] private GameObject sonarWavePrefab;
    private static readonly int WaveWidth = Shader.PropertyToID("_waveWidth");
    
    private void OnDestroy()
    {
        C = null;
    }

    private void Start()
    {
        C = this;
    }

    public static void GameoverEffect()
    {
        IncreaseVignette();
    }
    
    private static async UniTask IncreaseVignette()
    {
        var vol = C.deathVolume.GetComponent<Volume>();
        if (!vol)
            return;
        while (vol.weight < 1)
        {
            vol.weight += 0.01f;
            await UniTask.Delay(TimeSpan.FromSeconds(0.01f), ignoreTimeScale:true);
        }

        await UniTask.Yield();
    }

    public static void SpawnSonarWave(Vector3 position, float radius=17, float duration=4, int width=4)
    {
        var circle = Instantiate(C.sonarWavePrefab, position, Quaternion.identity).GetComponent<MeshRenderer>();
        circle.material.SetFloat(WaveWidth, width);
        Destroy(circle.gameObject, duration + 0.1f);
        circle.transform.DOScale( 2 * radius * circle.transform.localScale, duration);
        circle.material.DOFade(0, duration);
    }
}
