using UnityEngine;

public class Damageable : MonoBehaviour
{
    public int initialHealth = 100;
    public int currentHealth = 100;

    public void TakeDamage(int damage)
    {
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
