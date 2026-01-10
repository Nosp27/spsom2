using DG.Tweening;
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
        UpdateAllCells();
    }

    private int LerpValue(int inputValue)
    {
        return inputValue > 0 ? Mathf.Clamp((int)(1.0f * numCells * inputValue / maxValue), 1, numCells) : 0;
    }

    private void UpdateCells()
    {
        bool refill = currentFilled < currentValue;

        int min = refill ? currentFilled : currentValue;
        int max = refill ? currentValue : currentFilled;
        var targetColor = refill ? fillColor : emptyColor;

        for (int i = min; i < max; i++)
        {
            ColorCell(i, targetColor);
        }

        currentFilled = currentValue;
    }

    private void UpdateAllCells()
    {
        currentFilled = currentValue;
        for (int i = 0; i < numCells; i++)
        {
            var targetColor = i < currentFilled ? fillColor : emptyColor;
            ColorCell(i, targetColor);
        }
    }

    private void ColorCell(int i, Color targetColor)
    {
        if (Application.isPlaying)
        {
            cells[i].DOColor(targetColor, tweenDuration);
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
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = transform.GetChild(i).GetComponent<Image>();
        }

        UpdateAllCells();
    }
}