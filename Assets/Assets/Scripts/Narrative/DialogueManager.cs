using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

public class DialogueManager : MonoBehaviour
{
    private float[] _eventLastFireAt = new float[10];
    private int shipsTracking;
    
    void Start()
    {
        GameEvents.AddListener(GameEventTypes.DAMAGEABLE_DESTROYED, OnSomethingKilled);
        GameEvents.AddListener(GameEventTypes.ENEMY_TRACKS_PLAYER, OnEnemyTracks);
        GameEvents.AddListener(GameEventTypes.ENEMY_LOSES_PLAYER, OnEnemyLosePlayer);
        GameEvents.AddListener(GameEventTypes.APPROACH_MAP_BORDER, OnApproachMapBorder);
        GameEvents.AddListener(GameEventTypes.PLAYER_COLLISION_ENTER, PlayerCollisionEnter);
        SpawnInitMessages();
    }

    private async UniTask SpawnInitMessages()
    {
        Msg("ПРОТОКОЛ 'ПЕРВЫЙ КОНТАКТ': АКТИВЕН", 0.4f, 5f);
        await UniTask.Delay(TimeSpan.FromSeconds(0.4f));
        Msg("[ЗАГРУЗКА ПАРАМЕТРОВ]", 0f, 5f);
        await UniTask.Delay(TimeSpan.FromSeconds(1.6f));
        Msg("Системы прицеливания: активны", 0.85f, 5f);
        await UniTask.Delay(TimeSpan.FromSeconds(0.4f));
        Msg("Сканеры обнаружат. Смертельно опасно. Не использовать.", 0.85f, 5f);
        await UniTask.Delay(TimeSpan.FromSeconds(0.4f));
        Msg("Кнопка [E] включит двигатели", 0.85f, 5f);
        await UniTask.Delay(TimeSpan.FromSeconds(0.4f));
        Msg("Кнопка [S] замедление", 0.85f, 5f);
    }

    private void OnEnemyLosePlayer(HashSet<string> labels)
    {
        shipsTracking -= 1;
        if (!PassCooldown(0, 30) || shipsTracking > 0)
        {
            return;
        }
        Msg("Отраженного излучения не зафиксировано. Нас больше не сканируют");
    }

    private void OnEnemyTracks(HashSet<string> labels)
    {
        shipsTracking += 1;
        if (!PassCooldown(1, 30))
        {
            return;
        }
        Msg("Обнаружено активное сканирование");
    }
    
    private void OnApproachMapBorder(HashSet<string> _)
    {
        if (!PassCooldown(2, 60))
        {
            return;
        }
        Msg("Смотри границу… Не переходи… Они ждут…", 0f, 3f);
    }
    
    private void PlayerCollisionEnter(HashSet<string> _)
    {
        if (!PassCooldown(3, 20))
        {
            return;
        }
        Msg("[ПРОТОКОЛ БЕЗОПАСНОСТИ]", 1f, 7f);
        Msg("> Отключение двигателей при лобовом столкновении", 0.8f, 5f);
    }

    private void OnSomethingKilled(HashSet<string> labels)
    {
        if (labels.Contains("type=player"))
        {
            Msg("[ALERT] Связь потеряна", 0, 15f);
        }

        if (labels.Contains("size=small"))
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
        await UIController.SpawnMessage(text, speed, lifetime);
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