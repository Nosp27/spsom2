using System;
using DG.Tweening;
using Unity.AppUI.MVVM;
using UnityEngine;
using UnityEngine.UI;

public class SwitchAnimation : MonoBehaviour
{
    public Image[] changeColor;
    public Button btn;
    public RectTransform circleTr;
    public Color offColor = Color.red;
    public Color onColor = Color.green;
    
    [SerializeField] private bool isOn;
    
    [ContextMenuItem("Capture", "CaptureOffPosition")]
    [SerializeField] private Vector3 offCircleAnchoredPosition;
    
    [ContextMenuItem("Capture", "CaptureOnPosition")]
    [SerializeField] private Vector3 onCircleAnchoredPosition;
    private bool initDone;

    private void Start()
    {
        ChangeColor(isOn);
        if (btn)
        {
            btn.onClick.AddListener(() => Switch(!isOn));
        }
    }

    private void OnValidate()
    {
        if (Application.isPlaying)
            return;
        Switch(isOn);
    }

    private void CaptureOffPosition()
    {
        offCircleAnchoredPosition = circleTr.anchoredPosition;
    }
    
    private void CaptureOnPosition()
    {
        onCircleAnchoredPosition = circleTr.anchoredPosition;
    }

    public void Switch(bool on)
    {
        MoveSwitch(on);
        ChangeColor(on);
        isOn = on;
    }

    private void MoveSwitch(bool on)
    {
        var targetPos = on ? onCircleAnchoredPosition : offCircleAnchoredPosition;
        if (Application.isPlaying)
        {
            circleTr.DOKill(true);
            circleTr.DOAnchorPos(targetPos, 0.1f);
        }
        else
        {
            circleTr.anchoredPosition = targetPos;
        }
    }

    public void ChangeColor(bool on)
    {
        var targetColor = on ? onColor : offColor;
        foreach (var img in changeColor)
        {
            if (Application.isPlaying)
            {
                img.DOKill(true);
                img.DOColor(targetColor, 0.1f);
            }
            else
            {
                img.color = targetColor;
            }   
        }
    }
}
