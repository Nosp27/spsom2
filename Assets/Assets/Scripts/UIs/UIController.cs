using System;
using Unity.VisualScripting;
using UnityEngine;

public class UIController : MonoBehaviour
{
    private static UIController C;
    [SerializeField] private GameObject GameoverWindow;
    [SerializeField] private GameObject DialogueWindow;
    [SerializeField] private TextTyping DialogueTyping;
    
    private void OnDestroy()
    {
        C = null;
    }
    
    private void Awake()
    {
        C = this;
    }

    public static void SetDialogueWindow(bool visible)
    {
        C.DialogueWindow.SetActive(visible);
    }
    
    public static void TypeDialogue(string text)
    {
        C.DialogueTyping.Type(text);
    }
    
    public static void ShowGameoverWindow()
    {
        C.GameoverWindow.SetActive(true);
    }
}
