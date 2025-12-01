using System;
using UnityEngine;

public class Damageable : MonoBehaviour
{
    private DamageIndicator indicator;
    public int initialHealth = 100;
    public int currentHealth = 100;

    private void Start()
    {
        indicator = GetComponentInChildren<DamageIndicator>();
    }

    public void TakeDamage(int damage)
    {
        if (indicator)
        {
            indicator.Indicate(damage);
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
        Destroy(gameObject);
    }
}
