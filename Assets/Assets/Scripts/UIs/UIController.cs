using Cysharp.Threading.Tasks;
using UnityEngine;

public class UIController : MonoBehaviour
{
    private static UIController C;
    [SerializeField] private bool enableIntroOnStart;
    [SerializeField] private GameObject GameoverWindow;
    [SerializeField] private GameObject SuccessfulExtractWindow;
    [SerializeField] private GameObject FKey;
    [SerializeField] private GameObject DialogueWindow;
    [SerializeField] private GameObject IntroWindow;
    [SerializeField] private TextTyping DialogueTyping;
    [SerializeField] private MessageLogSpawner Messages;
    
    private void OnDestroy()
    {
        C = null;
    }
    
    private void Awake()
    {
        C = this;
    }

    private void Start()
    {
        if (IntroWindow && enableIntroOnStart)
        {
            IntroWindow.SetActive(true);
        }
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
    
    public static void HighlightFKey(bool yes)
    {
        C.FKey.SetActive(yes);
    }

    public static void ShowSuccessfulExtractWindow()
    {
        C.SuccessfulExtractWindow.SetActive(true);
    }

    public static async UniTask SpawnMessage(string text, float validPercent, float lifetime)
    {
        if (!C)
        {
            return;
        }
        await C.Messages.SpawnMessage(text, validPercent, lifetime);
    }
}
