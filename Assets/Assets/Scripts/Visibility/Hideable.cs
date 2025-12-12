using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(ColorChange))]
public class Hideable : MonoBehaviour
{
    public bool isVisible { get; private set; }
    public bool pinnable = true;
    private ColorChange colorChange;
    public bool controlColor = true;
    private bool remembered;
    private float forgetAt;
    private bool pinned;

    private bool oldIsRendered;
    private bool isRendered => isVisible || ((remembered || pinned) && pinnable);

    public UnityEvent onHide { get; private set; }
    public UnityEvent onReveal { get; private set; }

    void Start()
    {
        onHide = new UnityEvent();
        onReveal = new UnityEvent();
        
        VisibilityController.allHidables.Add(this);
        colorChange = GetComponent<ColorChange>();
        UpdateVisibility(true);
    }

    private void OnDestroy()
    {
        VisibilityController.allHidables.Remove(this);
    }

    private void OnDisable()
    {
        SetVisible(true);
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
        if (remembered)
        {
            MaybeHideByTTL();
        }
    }

    private void UpdateVisibility(bool force = false)
    {
        bool changed = force || (oldIsRendered != isRendered);
        oldIsRendered = isRendered;
        
        if (!changed)
        {
            return;
        }
        
        if (!controlColor)
        {
            colorChange.SetEnableRenderers(isRendered);
        } else
        {

            var targetColor = isRendered ? new Color(1, 1, 1, 1) : new Color(1, 1, 1, 0);
            colorChange.Tweak(targetColor);
        }
        
        if (isRendered)
        {
            onReveal.Invoke();
        }
        else
        {
            onHide.Invoke();
        }
    }
}