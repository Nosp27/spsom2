using UnityEngine;
using DG.Tweening;

public class ColorChange : MonoBehaviour
{
    private Renderer[] allRenderers;
    private bool flickInProgress;


    void Start()
    {
        allRenderers = GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        
    }
    
    
    public void Tweak(Color target, float speed = 1f)
    {
        foreach (var r in allRenderers)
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
        foreach (var r in allRenderers)
        {
            if (!r.material.HasColor("_Color"))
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