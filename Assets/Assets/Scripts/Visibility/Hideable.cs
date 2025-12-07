using UnityEngine;

[RequireComponent(typeof(ColorChange))]
public class Hideable : MonoBehaviour
{
    public bool isVisible { get; private set; }
    public bool pinnable = true;
    private float visibilityChangeSpeed = 5;
    private ColorChange colorChange;
    public bool controlColor = true;
    private bool remembered;
    private float forgetAt;
    private bool pinned;
    private bool isRendered => isVisible || ((remembered || pinned) && pinnable);

    void Start()
    {
        VisibilityController.allHidables.Add(this);
        colorChange = GetComponent<ColorChange>();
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
        if (remembered)
        {
            MaybeHideByTTL();
        }
    }

    private void UpdateVisibility()
    {
        // colorChange.SetEnableRenderers(isRendered);
        var targetColor = isRendered ? new Color(1, 1, 1, 1) : new Color(1, 1, 1, 0);
        print($"Tweak {targetColor}");
        colorChange.Tweak(targetColor);
    }
}