using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private ParticleSystem idleEffect;
    [SerializeField] private ParticleSystem dissapearEffect;
    private bool alive;
    public PlayerTrigger trigger { get; private set; }
    
    private void Start()
    {
        alive = true;
        trigger = GetComponent<PlayerTrigger>();
        trigger.onEnter.AddListener(_ => DestroyWaypoint());
    }

    private void DestroyWaypoint()
    {
        if (!alive)
        {
            return;
        }

        alive = false;
        idleEffect.Stop(true);
        Destroy(idleEffect.gameObject, 0.2f);
        dissapearEffect.Play(true);
        Destroy(gameObject, dissapearEffect.main.duration);
    }
}