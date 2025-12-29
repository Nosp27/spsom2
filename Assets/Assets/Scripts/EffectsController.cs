using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

public class EffectsController : MonoBehaviour
{
    private static EffectsController C;
    [SerializeField] private Volume deathVolume;
    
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
}
