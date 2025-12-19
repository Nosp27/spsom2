using System.Collections.Generic;
using UnityEngine;

public class TutorialFlow : MonoBehaviour
{
    [SerializeField] private GameObject waypoint;
    
    void Start()
    {
        GameEvents.AddListener(GameEventTypes.DAMAGEABLE_DESTROYED, OnDamageableDestroyed);
    }

    private void OnDamageableDestroyed(HashSet<string> labels)
    {
        if (labels.Contains("type=enemy"))
        {
            waypoint.SetActive(true);
        }
    }
}
