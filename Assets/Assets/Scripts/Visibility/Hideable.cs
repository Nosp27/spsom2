using System;
using UnityEngine;

public class Hideable : MonoBehaviour
{
    public bool isVisible { get; private set; }
    public bool pinnable = true;
    private float visibilityChangeSpeed = 5;
    private Renderer[] renderers;
    public bool controlColor = true;
    private bool remembered;
    private float forgetAt;
    private bool pinned;
    private bool isRendered => isVisible || ((remembered || pinned) && pinnable);

    void Start()
    {
        VisibilityController.allHidables.Add(this);
        renderers = GetComponentsInChildren<Renderer>();
    }

    private void OnDestroy()
    {
        VisibilityController.allHidables.Remove(this);
    }

    public void SetVisible(bool visibility)
    {
        isVisible = visibility;
        UpdateVisibility();
    }

    public void SetPin(bool pinned)
    {
        this.pinned = pinned;
        UpdateVisibility();
    }

    public void Remember(float sec)
    {
        if (remembered)
            return;

        remembered = true;
        UpdateVisibility();
        forgetAt = Mathf.Max(Time.time + sec, forgetAt);
    }

    public void MaybeHideByTTL()
    {
        if (Time.time > forgetAt)
        {
            remembered = false;
            UpdateVisibility();
        }
    }

    void Update()
    {
        SyncColor();
        if (remembered)
        {
            MaybeHideByTTL();
        }
    }

    private void UpdateVisibility()
    {
        if (controlColor)
            return;
        foreach (var r in renderers)
        {
            r.enabled = isRendered;
        }
    }

    private void SyncColor()
    {
        if (!controlColor)
        {
            return;
        }

        foreach (var r in renderers)
        {
            if (!r.material.HasColor("_Color"))
            {
                continue;
            }
            
            var matColor = r.material.color;
            
            if ((matColor.a == 1 && isRendered) || (matColor.a == 0 && !isRendered))
            {
                continue;
            }

            var newAlpha = matColor.a + (isRendered ? 1f : -1f) * visibilityChangeSpeed * Time.deltaTime;
            newAlpha = Mathf.Clamp01(newAlpha);

            if (newAlpha == 0)
            {
                r.enabled = false;
            }
            else
            {
                r.enabled = true;
            }

            matColor.a = newAlpha;
            r.material.color = matColor;
        }
    }
}