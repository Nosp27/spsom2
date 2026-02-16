using Assets.Scripts.Narrative;
using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{
    private ColorChange colorChange;
    private DamageIndicator indicator;
    public int initialHealth = 100;
    public int currentHealth = 100;
    public GameObject deathEffectInstance;
    public ParticleSystem dmgEffect;
    public float deathEffectDuration = 0.3f;

    public UnityEvent<int> onHealthChanged = new();
    public UnityEvent onKilled = new();

    public float LastBeenShotAt { get; private set; }

    private float continuousDamageAcc;
    private float continuousDamageThreshold = 5;

    private void Start()
    {
        currentHealth = initialHealth;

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
            colorChange.Flick(15f);
        }

        if (dmgEffect)
        {
            dmgEffect.Play(true);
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

    public void TakeContinuousDamage(float frameDamage)
    {
        if (Time.time - LastBeenShotAt > 3f)
        {
            continuousDamageAcc = 0;
        }
        
        LastBeenShotAt = Time.time;
        continuousDamageAcc += frameDamage;

        if (continuousDamageAcc > continuousDamageThreshold)
        {
            var intDmg = (int)continuousDamageAcc;
            TakeDamage(intDmg);
            continuousDamageAcc -= intDmg;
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

        GameEvents.C?.DAMAGEABLE_DESTROYED.Invoke(GameEventLabels.CollectFrom(this));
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