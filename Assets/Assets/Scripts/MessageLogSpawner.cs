using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Text;
using Random = UnityEngine.Random;

public class MessageLogSpawner : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    
    private static string symbols = @"· • ▪ ▫ ▄ ▀ ▬ █ # % & @ § ¶ ¬ ¢ £ ¥ ¤";
    private static char RandomSymbol => symbols[Random.Range(0, symbols.Length)];
    private static float delay => Random.Range(0.015f, 0.033f);
    private static float quickDelay => Random.Range(0.01f, 0.025f);

    [SerializeField] [TextArea] private string[] spawnOnStartup;

    private async void Start()
    {
        if (spawnOnStartup == null || spawnOnStartup.Length == 0)
        {
            return;
        }

        foreach (var msg in spawnOnStartup)
        {
            await SpawnMessage(msg, 0.2f, 1);
        }
    }
    
    public async UniTask SpawnMessage(string text, float validPercent, float lifetime)
    {
        var go = Instantiate(prefab, transform);
        var ugui = go.GetComponent<TextMeshProUGUI>();
        await AnimateText(text, validPercent, x => ugui.SetText(x));
        if (lifetime > 0)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(lifetime));
            await ugui.DOFade(0, 0.3f).AsyncWaitForCompletion();
            Destroy(go);
        }
    }
    
    public static async UniTask AnimateText(string text, float validPercent, Action<string> textSetter)
    {
        validPercent = Mathf.Clamp01(validPercent);
        StringBuilder sb = new StringBuilder();
        List<int> mutatedSymbols = new List<int>();
        var textLen = text.Length;
        for (int i = 0; i < textLen; i++)
        {
            if (Random.value < validPercent)
            {
                sb.Append(text[i]);
            }
            else
            {
                mutatedSymbols.Add(i);
                sb.Append(RandomSymbol);
            }
            
            textSetter.Invoke(sb.ToString());
            if (i % 3 == 0)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(quickDelay));
            }
        }

        int iToFix;
        int iToChange;
        try
        {
            while (mutatedSymbols.Count > 1)
            {
                iToFix = mutatedSymbols[Random.Range(0, mutatedSymbols.Count)];
                mutatedSymbols.Remove(iToFix);
                iToChange = mutatedSymbols[Random.Range(0, mutatedSymbols.Count)];
                sb[iToFix] = text[iToFix];
                sb[iToChange] = RandomSymbol;
                textSetter.Invoke(sb.ToString());
                await UniTask.Delay(TimeSpan.FromSeconds(delay));
            }
            textSetter.Invoke(text);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
}
