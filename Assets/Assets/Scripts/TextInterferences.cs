using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class TextInterferences : MonoBehaviour
{
    private static string symbols = @"· • ▪ ▫ ▄ ▀ ▬ █ # % & @ § ¶ ¬ ¢ £ ¥ ¤";
    private static char RandomSymbol => symbols[Random.Range(0, symbols.Length)];
    private static float delay => Random.Range(0.02f, 0.1f);
    private static float quickDelay => Random.Range(0.02f, 0.04f);

    public static async UniTask AnimateText(string text, Action<string> textSetter)
    {
        StringBuilder sb = new StringBuilder();
        List<int> mutatedSymbols = new List<int>();
        var textLen = text.Length;
        for (int i = 0; i < textLen; i++)
        {
            mutatedSymbols.Add(i);
            sb.Append(RandomSymbol);
            textSetter.Invoke(sb.ToString());
            await UniTask.Delay(TimeSpan.FromSeconds(quickDelay));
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
