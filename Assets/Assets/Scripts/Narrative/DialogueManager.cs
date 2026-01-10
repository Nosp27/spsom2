using System;
using Assets.Scripts.Narrative;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

public class DialogueManager : MonoBehaviour
{
    private float[] _eventLastFireAt = new float[10];
    private int shipsTracking;
    
    void Start()
    {
        GameEvents.C?.DAMAGEABLE_DESTROYED.AddListener(OnSomethingKilled);
        GameEvents.C?.APPROACH_MAP_BORDER.AddListener(OnApproachMapBorder);
    }
    
    private void OnApproachMapBorder(Labels _)
    {
        if (!PassCooldown(2, 60))
        {
            return;
        }
        Msg("Смотри границу… Не переходи… Они ждут…", 0f, 3f);
    }

    private void OnSomethingKilled(Labels labels)
    {
        if (labels.type == "player")
        {
            Msg("[ALERT] Связь потеряна", 0, 15f);
            return;
        }

        if (labels.size == "small")
        {
            Msg(Any(
                    "Цель стерта. Обломки испускают слабый когерентный сигнал",
                    "Маленькая сигнатура стерта с радаров",
                    "Еще один сигнал погас. Это к лучшему"
                )
            );
            return;
        }
    }

    private string Any(params string[] ss)
    {
        return ss[Random.Range(0, ss.Length)];
    }

    private async UniTask Msg(string text, float speed=0.7f, float lifetime=1f)
    {
        try
        {
            await UIController.SpawnMessage(text, speed, lifetime);
        }
        catch (NullReferenceException e)
        {
            Debug.LogException(e);
        }
    }

    private bool PassCooldown(int idx, float cooldown)
    {
        if (_eventLastFireAt[idx] == 0)
        {
            _eventLastFireAt[idx] = Time.unscaledTime;
            return true;
        }

        if (_eventLastFireAt[idx] > 0 && cooldown == -1)
        {
            return false;
        }

        if (_eventLastFireAt[idx] + cooldown < Time.unscaledTime)
        {
            _eventLastFireAt[idx] = Time.unscaledTime;
            return true;
        }
        return false;
    }
}