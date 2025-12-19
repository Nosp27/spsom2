using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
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
            allRenderers = GetComponentsInChildren<Renderer>()
                .Where(x => x.gameObject.layer != LayerMask.NameToLayer("UI")).ToArray();
        }

        return allRenderers;
    }


    public async UniTask Tweak(Color target, float speed = 1f, bool tween = true)
    {
        List<Task> tasks = new List<Task>();
        foreach (var r in EnsureAllRenderers())
        {
            foreach (var mat in r.materials)
            {
                if (!mat.HasColor("_Color"))
                {
                    continue;
                }

                if (tween)
                {
                    tasks.Add(mat.DOColor(target, 1f / speed).AsyncWaitForCompletion());
                }
                else
                {
                    mat.color = target;
                }
            }
        }

        if (tasks.Count > 0)
        {
            await Task.WhenAll(tasks.ToArray());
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