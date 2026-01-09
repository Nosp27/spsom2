using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public enum GameEventTypes
{
    DAMAGEABLE_DESTROYED,
    ENEMY_START_TRACKING_PLAYER,
    ENEMY_LOSES_PLAYER,
    APPROACH_MAP_BORDER,
    PLAYER_COLLISION_ENTER,
    PLAYER_COLLECTS_ITEM
}

public class GameEvents : MonoBehaviour
{
    private Dictionary<GameEventTypes, UnityEvent<HashSet<string>>> Catalog = new()
    {
        {GameEventTypes.DAMAGEABLE_DESTROYED, new UnityEvent<HashSet<string>>()},
        {GameEventTypes.ENEMY_START_TRACKING_PLAYER, new UnityEvent<HashSet<string>>()},
        {GameEventTypes.ENEMY_LOSES_PLAYER, new UnityEvent<HashSet<string>>()},
        {GameEventTypes.APPROACH_MAP_BORDER, new UnityEvent<HashSet<string>>()},
        {GameEventTypes.PLAYER_COLLISION_ENTER, new UnityEvent<HashSet<string>>()},
        { GameEventTypes.PLAYER_COLLECTS_ITEM, new UnityEvent<HashSet<string>>() }
    };
    
    private static GameEvents C;

    private void Awake()
    {
        C = this;
    }

    private void OnDestroy()
    {
        foreach (var kv in Catalog)
        {
            kv.Value.RemoveAllListeners();
        }
    }

    private static bool IsStandaloneReady(GameEventTypes et)
    {
        if (!C)
        {
            Debug.LogWarning($"Failed to register or invoke event {et}! Standalone not ready");
            return false;
        }
        return true;
    }

    private UnityEvent<HashSet<string>> ResolveEvent(GameEventTypes et)
    {
        return Catalog[et];
    }
    
    public static void Invoke(GameEventTypes eventType, HashSet<string> labels)
    {
        if (!IsStandaloneReady(eventType))
            return;
        C.ResolveEvent(eventType).Invoke(labels);
    }
    
    public static void AddListener(GameEventTypes eventType, UnityAction<HashSet<string>> call)
    {
        if (!IsStandaloneReady(eventType))
            return;
        C.ResolveEvent(eventType).AddListener(call);
    }
    
    public static void RemoveListener(GameEventTypes eventType, UnityAction<HashSet<string>> call)
    {
        if (!IsStandaloneReady(eventType))
            return;
        C.ResolveEvent(eventType).RemoveListener(call);
    }
}
