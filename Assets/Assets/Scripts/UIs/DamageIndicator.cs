using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class DamageIndicator : MonoBehaviour
{
    [SerializeField] private float floatingSpeed = 7;
    [SerializeField] private float numSteps = 10;
    [SerializeField] private float randomizePosition = 2;
    private TextMeshPro textRef;
    private Color initialColor;

    private void Start()
    {
        textRef = GetComponentInChildren<TextMeshPro>();
        textRef.gameObject.SetActive(false);
        initialColor = textRef.color;
    }

    public void Indicate(int number)
    {
        Animate(number);
    }

    private async UniTask Animate(int number)
    {
        var text = Instantiate(textRef.gameObject, transform).GetComponent<TextMeshPro>();
        var rand = Random.insideUnitSphere;
        rand = rand.normalized * (Mathf.Clamp(rand.magnitude, 0.3f, 1f) * randomizePosition);
        rand.y = 0;
        text.transform.localPosition = rand;
        text.gameObject.SetActive(true);
        text.text = number.ToString();
        text.color = initialColor;

        for (int i = 0; i < numSteps; i++)
        {
            text.transform.position += (floatingSpeed * Time.deltaTime) * Vector3.up;
            var lerpValue = i / numSteps;
            var color = new Color(initialColor.r, initialColor.g, initialColor.b, Mathf.Clamp01(1 - lerpValue));
            text.color = color;
            await UniTask.Delay(TimeSpan.FromSeconds(0.02f));
        }

        Destroy(text.gameObject);
    }
}