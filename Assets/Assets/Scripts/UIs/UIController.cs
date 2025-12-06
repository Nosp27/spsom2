using System;
using UnityEngine;

public class UIController : MonoBehaviour
{
    private static UIController C;
    [SerializeField] private GameObject GameoverWindow;

    private void Awake()
    {
        C = this;
    }

    public static void ShowGameoverWindow()
    {
        C.GameoverWindow.SetActive(true);
    }
}
