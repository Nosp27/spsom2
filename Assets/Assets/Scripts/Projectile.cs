using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Visual Effects")] [SerializeField]
    private TrailRenderer trail;

    [SerializeField] private ParticleSystem impactEffect;
    [SerializeField] private Light glowLight;

    public LayerMask damageLayers;
    public LayerMask homingLayers;

    private int damage;
    private float speed;
    private float lifetime;
    private Rigidbody rb;

    private Transform homingTarget;

    public void Initialize(float projectileSpeed, float projectileLifetime, int dmg, bool homing)
    {
        speed = projectileSpeed;
        lifetime = projectileLifetime;
        damage = dmg;
        rb = GetComponent<Rigidbody>();
        if (homing)
        {
            AssignHomingTarget();
        }

        Destroy(gameObject, lifetime);
    }

    public void AssignHomingTarget()
    {
        RaycastHit hit;
        var ray = new Ray(transform.position, transform.forward);
        var hasHit = Physics.SphereCast(ray, 20, out hit, speed * lifetime, homingLayers);
        if (!hasHit)
            return;

        if (U.IsClearViewRay(transform.position, hit.transform.position))
        {
            homingTarget = hit.transform;
        }
    }

    void Update()
    {
        if (!rb)
        {
            transform.position += transform.forward * speed * Time.deltaTime;
        }
        else
        {
            rb.linearVelocity = transform.forward * speed;
        }

        if (homingTarget)
        {
            Debug.DrawRay(transform.position, transform.forward, Color.green);
            Debug.DrawLine(transform.position, homingTarget.position, Color.blue);
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                Quaternion.LookRotation(
                    (homingTarget.position - transform.position).normalized,
                    Vector3.up
                ),
                Time.deltaTime
            );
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