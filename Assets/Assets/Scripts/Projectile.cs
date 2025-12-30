using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Visual Effects")]
    [SerializeField] private TrailRenderer trail;
    [SerializeField] private ParticleSystem impactEffect;
    [SerializeField] private Light glowLight;
    
    public LayerMask damageLayers;
    
    private int damage;
    private float speed;
    private float lifetime;
    private Rigidbody rb;
    
    public void Initialize(float projectileSpeed, float projectileLifetime, int dmg)
    {
        speed = projectileSpeed;
        lifetime = projectileLifetime;
        damage = dmg;
        rb = GetComponent<Rigidbody>();
        
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speed;
        }
        
        Destroy(gameObject, lifetime);
    }
    
    void Update()
    {
        if (rb == null)
        {
            transform.position += transform.forward * speed * Time.deltaTime;
        }
    }
    
    void OnCollisionEnter(Collision other)
    {
        if (((1 << other.gameObject.layer) & damageLayers) != 0)
        {
            Damageable damageable = other.collider.GetComponentInParent<Damageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage);
            }
            
            if (impactEffect != null)
            {
                ParticleSystem impact = Instantiate(impactEffect, transform.position, Quaternion.identity);
                Destroy(impact.gameObject, 2f);
            }
            
            Destroy(gameObject);
        }
    }
}