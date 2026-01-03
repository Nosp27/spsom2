using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{
    private ColorChange colorChange;
    private DamageIndicator indicator;
    public int initialHealth = 100;
    public int currentHealth = 100;
    public GameObject deathEffectInstance;
    public float deathEffectDuration = 0.3f;

    public UnityEvent<int> onHealthChanged;
    public UnityEvent onKilled;

    public float LastBeenShotAt { get; private set; }

    private void Start()
    {
        currentHealth = initialHealth;
        onHealthChanged = new UnityEvent<int>();
        onKilled = new UnityEvent();

        colorChange = GetComponent<ColorChange>();
        indicator = GetComponentInChildren<DamageIndicator>();
    }

    public void TakeDamage(int damage)
    {
        if (indicator)
        {
            indicator.Indicate(damage);
        }

        if (colorChange)
        {
            colorChange.Flick(Color.red, 15f);
        }

        currentHealth -= damage;

        LastBeenShotAt = Time.time;
        onHealthChanged.Invoke(Mathf.Max(0, currentHealth));
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
            onKilled.Invoke();
        }
    }

    public void Heal(int heal)
    {
        currentHealth += heal;
        onHealthChanged.Invoke(currentHealth);
    }

    public void Die()
    {
        if (deathEffectInstance)
        {
            deathEffectInstance.SetActive(true);
            deathEffectInstance.transform.SetParent(null);
            Destroy(deathEffectInstance, deathEffectDuration);
        }

        GameEvents.Invoke(GameEventTypes.DAMAGEABLE_DESTROYED, GameEventLabels.CollectFrom(this));
        Destroy(gameObject);
    }

    public bool BeenHitRecently(float time)
    {
        if (LastBeenShotAt == 0)
        {
            return false;
        }

        return Time.time < LastBeenShotAt + time;
    }
}