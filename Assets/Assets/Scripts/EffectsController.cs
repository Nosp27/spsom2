using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class EffectsController : MonoBehaviour
{
    private static EffectsController C;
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
        C.StartCoroutine(IncreaseVignette());
    }
    
    private static IEnumerator IncreaseVignette()
    {
        var vol = GameObject.Find("Death Volume").GetComponent<Volume>();
        if (!vol)
            yield break;
        while (vol.weight < 1)
        {
            vol.weight += 0.01f;
            yield return new WaitForSeconds(0.01f);
        }

        yield return null;
    }
}
