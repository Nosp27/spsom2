using System;
using System.Collections;
using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private bool ColorFlick;
    private ColorChange colorChange;
    private DamageIndicator indicator;
    public int initialHealth = 100;
    public int currentHealth = 100;
    public GameObject deathEffectInstance;
    public float deathEffectDuration = 0.3f;

    private void Start()
    {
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

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    public void Die()
    {
        if (deathEffectInstance)
        {
            deathEffectInstance.SetActive(true);
            deathEffectInstance.transform.SetParent(null);
            Destroy(deathEffectInstance, deathEffectDuration);
        }
        Destroy(gameObject);
    }
}
