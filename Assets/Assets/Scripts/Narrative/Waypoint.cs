using System;
using UnityEngine;
using UnityEngine.Events;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private float minDistance = 12;
    [SerializeField] private ParticleSystem idleEffect;
    [SerializeField] private ParticleSystem dissapearEffect;
    private bool alive = true;
    public UnityEvent onReach;

    private void Awake()
    {
        onReach = new UnityEvent();
    }

    private void Update()
    {
        if (!alive || !LevelController.player)
        {
            return;
        }
        
        var player = LevelController.player;
        var distance = GetDistance(player);

        if (distance < minDistance)
        {
            onReach.Invoke();
            DestroyWaypoint();
        }
    }

    private void DestroyWaypoint()
    {
        alive = false;
        idleEffect.Stop(true);
        Destroy(idleEffect.gameObject, 0.2f);
        dissapearEffect.Play(true);
        Destroy(gameObject, dissapearEffect.main.duration);
    }

    private float GetDistance(GameObject player)
    {
        return Vector3.Distance(player.transform.position, transform.position);
    }
}