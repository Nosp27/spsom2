using UnityEngine;
using DG.Tweening;

public class ColorChange : MonoBehaviour
{
    private Renderer[] allRenderers;
    private bool flickInProgress;


    Renderer[] EnsureAllRenderers()
    {
        if (allRenderers == null)
        {
            allRenderers = GetComponentsInChildren<Renderer>();
        }

        return allRenderers;
    }

    void Update()
    {
        
    }
    
    
    public void Tweak(Color target, float speed = 1f)
    {
        foreach (var r in EnsureAllRenderers())
        {
            if (!r.material.HasColor("_Color"))
            {
                continue;
            }
            r.material.DOColor(target, 1f / speed);
        }
    }

    public void Flick(Color target, float speed = 1f)
    {
        if (flickInProgress)
        {
            return;
        }
        
        flickInProgress = true;
        foreach (var r in EnsureAllRenderers())
        {
            if (!r || !r.material.HasColor("_Color"))
            {
                continue;
            }

            var tween = r.material.DOColor(target, 1f / speed);
            tween.OnComplete(() => tween.Rewind());
            tween.OnRewind(() => flickInProgress = false);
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