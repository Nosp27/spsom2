using System.Collections.Generic;
using Assets.Scripts.Narrative;
using UnityEngine;

public class TutorialFlow : MonoBehaviour
{
    [SerializeField] private GameObject waypoint;
    
    void Start()
    {
        GameEvents.C?.DAMAGEABLE_DESTROYED.AddListener(OnDamageableDestroyed);
    }

    private void OnDamageableDestroyed(Labels labels)
    {
        if (labels.type == "enemy")
        {
            waypoint.SetActive(true);
        }
    }
}
