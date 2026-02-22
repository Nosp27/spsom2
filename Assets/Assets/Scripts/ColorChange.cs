using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Unity.VisualScripting;

public class ColorChange : MonoBehaviour
{
    private Renderer[] allRenderers;
    private float lastFlickAt;
    private float flickSpeed = 1f;
    private float fadeSpeed = 1f;
    private float lastFadeAt = -1;
    private int fadeDirection = 1;
    private float flickPhase;
    private float fadePhase;


    Renderer[] EnsureAllRenderers()
    {
        if (allRenderers == null)
        {
            allRenderers = GetComponentsInChildren<Renderer>()
                .Where(x => x.gameObject.layer != LayerMask.NameToLayer("UI")).ToArray();
        }

        return allRenderers;
    }

    private void Update()
    {
        Step();
    }

    private void Step()
    {
        Color color = default;
        var alpha = -1f;

        flickPhase = lastFlickAt == 0 ? 0 : (Time.time - lastFlickAt) * flickSpeed;
        if (flickPhase > 1)
        {
            flickPhase = 1;
            lastFlickAt = 0;
        }
        if (flickPhase is <= 1 and > 0)
        {
            var flickFactor = -Mathf.Abs(2 * flickPhase - 1) + 1;
            color = Color.Lerp(Color.white, Color.red, flickFactor);
        }

        fadePhase = lastFadeAt == -1 ? 0 : (Time.time - lastFadeAt) * fadeSpeed;
        if (fadePhase > 1)
        {
            fadePhase = 1;
            lastFadeAt = -1;
        }
        if (fadePhase is > 0 and <= 1)
        {
            alpha = fadeDirection == 1 ? fadePhase : 1 - fadePhase;
        }

        if (color != default || alpha >= 0)
        {
            ChangeColorImmediately(color, alpha);
        }
    }


    public async UniTask Fade(bool on, float speed = 1f, bool immideate = false)
    {
        var newFadeDirection = on ? 1 : -1;
        if (fadeDirection == newFadeDirection)
        {
            return;
        }

        if (immideate)
        {
            ChangeColorImmediately(default, on ? 1 : 0);
            lastFadeAt = -1;
            fadeDirection = on ? 1 : -1;
            return;
        }
        
        lastFadeAt = Time.time;
        fadeSpeed = speed;
        fadeDirection = on ? 1 : -1;
        await UniTask.Delay(TimeSpan.FromSeconds(1f / speed));
    }

    public async UniTask Flick(float speed = 1f)
    {
        lastFlickAt = Time.time;
        flickSpeed = speed;
        await UniTask.Delay(TimeSpan.FromSeconds(1f / speed));
    }

    private void ChangeColorImmediately(Color target, float alpha)
    {
        foreach (var r in EnsureAllRenderers())
        {
            if (!r)
            {
                continue;
            }

            foreach (var mat in r.materials)
            {
                if (!mat.HasColor("_Color"))
                {
                    continue;
                }

                var color = mat.color;
                bool change = false;
                if (target != default)
                {
                    color = target;
                    change = true;
                }

                if (alpha is >= 0 and <= 1)
                {
                    color = color.WithAlpha(alpha);
                    change = true;
                }

                if (change)
                {
                    mat.color = color;
                }
            }
        }
    }

    public void SetEnableRenderers(bool target)
    {
        foreach (var r in allRenderers)
        {
            r.enabled = target;
        }
    }
}