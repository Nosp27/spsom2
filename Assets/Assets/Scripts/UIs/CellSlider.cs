using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

public class CellSlider : MonoBehaviour
{
    [SerializeField] private Color fillColor = Color.whiteSmoke;
    [SerializeField] private Color emptyColor = Color.darkGray;
    [SerializeField] private float tweenDuration = 0.12f;
    [SerializeField] private int sliderValue = 0;
    public int maxValue = 100;

    private int currentUserValue;
    public int CurrentValue => currentUserValue;
    public float CurrentRatio => 1.0f * currentValue / numCells;

    private int currentValue;

    private int currentFilled;
    private int numCells;
    private Image[] cells;
    private TweenerCore<Color, Color, ColorOptions>[] fillTweeners;

    private void OnValidate()
    {
        if (Application.isPlaying)
            return;
    
        Init();
        SetValue(sliderValue);
    }

    public void SetValue(int value)
    {
        currentUserValue = value;
        currentValue = LerpValue(value);
        UpdateCells();
    }

    public void SetValue(float ratio)
    {
        var value = ratio > 0 ? (int)Mathf.Clamp(numCells * ratio, 1, numCells) : 0;
        currentUserValue = value;
        currentValue = value;
        UpdateCells();
    }

    private int LerpValue(int inputValue)
    {
        return inputValue > 0 ? Mathf.Clamp((int)(1.0f * numCells * inputValue / maxValue), 1, numCells) : 0;
    }

    private void UpdateCells()
    {
        for (int i = 0; i < numCells; i++)
        {
            ColorCell(i, i < currentValue ? fillColor : emptyColor);
        }
        currentFilled = currentValue;
    }

    private void ColorCell(int i, Color targetColor)
    {
        if ((targetColor == fillColor) == (i < currentFilled))
        {
            return;
        }
        
        if (Application.isPlaying)
        {
            fillTweeners[i].ChangeEndValue(targetColor, true).Restart();
        }
        else
        {
            cells[i].color = targetColor;
        }
    }

    void Start()
    {
        Init();
    }

    public void Init()
    {
        numCells = transform.childCount;
        cells = new Image[numCells];
        fillTweeners = new TweenerCore<Color, Color, ColorOptions>[numCells];
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = transform.GetChild(i).GetComponent<Image>();
            cells[i].color = emptyColor;
            fillTweeners[i] = cells[i].DOColor(Color.white, tweenDuration).SetAutoKill(false).Pause();
        }

        currentFilled = 0;
        UpdateCells();
    }
}