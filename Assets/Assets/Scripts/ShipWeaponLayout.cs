using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class ShipWeaponLayout : MonoBehaviour
{
    public bool inputControlled = false;
    
    [Header("Primary Weapon")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform[] firePoints;
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private float projectileSpeed = 40f;
    [SerializeField] private float projectileLifetime = 3f;
    [SerializeField] private bool aimable = false;
    
    [Header("Weapon Effects")]
    [SerializeField] private AudioClip fireSound;
    [SerializeField] private ParticleSystem muzzleFlashPrefab;
    [SerializeField] private float screenShakeIntensity = 0.1f;
    [SerializeField] private float screenShakeDuration = 0.05f;
    
    [Header("Weapon Heat")]
    [SerializeField] private float heatPerShot = 0.1f;
    [SerializeField] private float heatDissipationRate = 0.3f;
    [SerializeField] private float overheatThreshold = 1f;
    [SerializeField] private ParticleSystem overheatParticles;
    
    [Header("Advanced Settings")]
    [SerializeField] private bool autoFire = false;
    [SerializeField] private float spreadAngle = 2f;
    [SerializeField] private bool alternatingFire = true;
    
    private AudioSource audioSource;
    private Camera mainCamera;
    private float nextFireTime;
    private float currentHeat;
    private bool isOverheated;
    private int currentFirePointIndex;
    private Vector3 currentAimTarget;
    
    // Public events for UI
    public System.Action<float> OnHeatChanged;
    public System.Action<bool> OnOverheatChanged;

    private InputAction attackAction;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
            
        mainCamera = Camera.main;
        
        // Set up audio source
        audioSource.spatialBlend = 0.8f;
        audioSource.volume = 0.7f;

        if (inputControlled)
        {
            attackAction = InputSystem.actions.FindAction("Attack");
        }
    }

    public void SetAimTarget(Vector3 aimTarget)
    {
        currentAimTarget = aimTarget;
    }
    
    void Update()
    {
        if (inputControlled)
        {
            SetAimTarget(CursorController.CurrentMousePosition);
            if (attackAction.WasPerformedThisFrame() || (attackAction.inProgress && autoFire))
            {
                Fire();
            }
        }
        
        UpdateHeat();
    }
    
    public void Fire()
    {
        if (isOverheated) return;

        if (Time.time < nextFireTime)
        {
            return;
        }
        
        _Fire();
        nextFireTime = Time.time + fireRate;
    }
    
    private void _Fire()
    {
        if (firePoints.Length == 0) return;
        
        // Determine which fire points to use
        if (alternatingFire && firePoints.Length > 1)
        {
            // Alternate between fire points for visual variety
            StartCoroutine(StaggeredFire());
        }
        else
        {
            // Fire from all points simultaneously
            foreach (var firePoint in firePoints)
            {
                CreateProjectile(firePoint);
            }
        }
        
        currentHeat += heatPerShot;
        if (currentHeat >= overheatThreshold)
        {
            StartOverheat();
        }
        
        OnHeatChanged?.Invoke(currentHeat / overheatThreshold);
        
        if (fireSound != null)
            audioSource.PlayOneShot(fireSound);
            
        // if (mainCamera != null)
        //     StartCoroutine(ScreenShake());
    }
    
    private IEnumerator StaggeredFire()
    {
        for (int i = 0; i < firePoints.Length; i++)
        {
            CreateProjectile(firePoints[currentFirePointIndex]);
            currentFirePointIndex = (currentFirePointIndex + 1) % firePoints.Length;
            
            if (i < firePoints.Length - 1) // Don't wait after the last shot
                yield return new WaitForSeconds(0.03f);
        }
    }
    
    private void CreateProjectile(Transform firePoint)
    {
        if (projectilePrefab == null) return;
        
        Vector3 spread = Vector3.zero;
        if (spreadAngle > 0)
        {
            spread = new Vector3(
                Random.Range(-spreadAngle, spreadAngle),
                0,
                Random.Range(-spreadAngle, spreadAngle)
            );
        }

        var initialRotation = firePoint.rotation;
        if (aimable)
        {
            initialRotation = Quaternion.LookRotation(currentAimTarget - firePoint.position, Vector3.up);
        }
        
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, initialRotation);
        
        if (spread != Vector3.zero)
        {
            projectile.transform.Rotate(spread);
        }
        
        if (muzzleFlashPrefab != null)
        {
            ParticleSystem muzzleFlash = Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation);
            muzzleFlash.transform.parent = firePoint;
            Destroy(muzzleFlash.gameObject, 1f);
        }
        
        // Set up projectile
        Projectile projComponent = projectile.GetComponent<Projectile>();
        if (projComponent != null)
        {
            projComponent.Initialize(projectileSpeed, projectileLifetime);
        }
        else
        {
            // Fallback: simple rigidbody movement
            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 velocity = (firePoint.forward + spread.normalized * 0.1f) * projectileSpeed;
                rb.linearVelocity = velocity;
            }
        }
        
        // Destroy projectile after lifetime
        Destroy(projectile, projectileLifetime);
    }
    
    private void UpdateHeat()
    {
        if (isOverheated) return;
        
        // Dissipate heat over time
        if (currentHeat > 0)
        {
            currentHeat -= heatDissipationRate * Time.deltaTime;
            currentHeat = Mathf.Clamp(currentHeat, 0, overheatThreshold);
            OnHeatChanged?.Invoke(currentHeat / overheatThreshold);
        }
    }
    
    private void StartOverheat()
    {
        isOverheated = true;
        OnOverheatChanged?.Invoke(true);
        
        if (overheatParticles != null)
            overheatParticles.Play();
            
        StartCoroutine(CoolDown());
    }
    
    private IEnumerator CoolDown()
    {
        // Wait for heat to dissipate completely
        yield return new WaitForSeconds(currentHeat / heatDissipationRate);
        
        currentHeat = 0;
        isOverheated = false;
        OnOverheatChanged?.Invoke(false);
        OnHeatChanged?.Invoke(0);
    }
    
    private IEnumerator ScreenShake()
    {
        if (mainCamera == null) yield break;
        
        Vector3 originalPos = mainCamera.transform.localPosition;
        float elapsed = 0f;
        
        while (elapsed < screenShakeDuration)
        {
            float x = Random.Range(-1f, 1f) * screenShakeIntensity;
            float y = Random.Range(-1f, 1f) * screenShakeIntensity;
            
            mainCamera.transform.localPosition = new Vector3(x, y, originalPos.z);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        mainCamera.transform.localPosition = originalPos;
    }
    
    // Public methods for power-ups or upgrades
    public void IncreaseFireRate(float multiplier)
    {
        fireRate /= multiplier;
    }
    
    public void DecreaseSpread(float reduction)
    {
        spreadAngle = Mathf.Max(0, spreadAngle - reduction);
    }
    
    public void AddFirePoint(Transform newFirePoint)
    {
        System.Array.Resize(ref firePoints, firePoints.Length + 1);
        firePoints[firePoints.Length - 1] = newFirePoint;
    }
}