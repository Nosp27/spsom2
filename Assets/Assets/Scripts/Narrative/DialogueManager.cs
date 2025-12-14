using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private EventChannel EnemyShipDestroyed;
    void Start()
    {
        EnemyShipDestroyed.AddListener(() => Msg("ЛОГ: Сигнатура \"Следопыт-7\" стерта. Не оставляйте обломков."));
    }

    void Msg(string text)
    {
        UIController.SpawnMessage(text);
    }
}
