using Assets.Scripts.Narrative;
using Cysharp.Threading.Tasks;
using TMPro;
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
    [SerializeField] private Transform NotificationWindow;
    [SerializeField] private GameObject NotificationPrefab;
    public PlayerStatsUI PlayerStatsUI;
    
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
        
        if (NotificationWindow && NotificationPrefab)
        {
            GameEvents.C?.PLAYER_COLLECTS_ITEM.AddListener(ItemCollectListener);
        }
        GameEvents.C?.EXTRACTION.AddListener(ShowSuccessfulExtractWindow);
        
        // Pool notifications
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
        C.Messages.gameObject.SetActive(false);
        C.PlayerStatsUI.gameObject.SetActive(false);
        C.GameoverWindow.SetActive(true);
    }
    
    public static void HighlightFKey(bool yes)
    {
        C.FKey.SetActive(yes);
    }

    public static void ShowSuccessfulExtractWindow()
    {
        C.Messages.gameObject.SetActive(false);
        C.PlayerStatsUI.gameObject.SetActive(false);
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

    private void ItemCollectListener(Labels l)
    {
        AddNotification($"got item: {l.type}");
    }

    public static void AddNotification(string text)
    {
        if (!C)
        {
            return;
        }

        var obj = Instantiate(C.NotificationPrefab, C.NotificationWindow);
        obj.GetComponentInChildren<TextMeshProUGUI>().text = text;
    }
}
