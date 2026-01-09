using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SwitchAnimation : MonoBehaviour
{
    public Image baseImg;
    public Image circleImg;
    public Button btn;

    private RectTransform circleTr;
    public Color leftColor = Color.white;
    public Color rightColor = Color.white;

    private float initialXPosition;
    private bool isRight;
    private bool initDone;

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        if (initDone)
            return;
        isRight = false;
        circleTr = circleImg.GetComponent<RectTransform>();
        ChangeColor(false);
        initialXPosition = circleTr.anchoredPosition.x;
        if (btn)
        {
            btn.onClick.AddListener(() => Move(!isRight));
        }

        initDone = true;
    }

    public void Move(bool right)
    {
        var targetPos = circleTr.anchoredPosition;
        if (right)
        {
            targetPos.x = -initialXPosition;
        }
        else
        {
            targetPos.x = initialXPosition;
        }

        circleTr.DOKill(true);
        circleTr.DOAnchorPos(targetPos, 0.1f);
        ChangeColor(right);
        isRight = right;
    }

    public void ChangeColor(bool right)
    {
        baseImg.DOKill(true);
        circleImg.DOKill(true);
        baseImg.DOColor(right ? rightColor : leftColor, 0.1f);
        circleImg.DOColor(right ? rightColor : leftColor, 0.1f);
    }
}
