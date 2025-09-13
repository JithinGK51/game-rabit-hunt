using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float damage = 100f;
    public float range = 100f;
    public float speed = 50f;
    public float lifetime = 10f;
    public bool isPenetrating = false;
    
    [Header("Effects")]
    public GameObject hitEffect;
    public GameObject trailEffect;
    public AudioClip hitSound;
    public AudioClip flySound;
    
    [Header("Physics")]
    public float gravity = 9.81f;
    public bool useGravity = true;
    public LayerMask hitLayers = -1;
    
    private Vector3 startPosition;
    private Vector3 velocity;
    private bool hasHit = false;
    private AudioSource audioSource;
    private TrailRenderer trailRenderer;
    
    // Events
    public System.Action<GameObject, Vector3> OnHit;
    public System.Action OnDestroyed;
    
    private void Start()
    {
        startPosition = transform.position;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
            
        // Setup trail effect
        if (trailEffect != null)
        {
            trailRenderer = GetComponent<TrailRenderer>();
            if (trailRenderer == null)
                trailRenderer = gameObject.AddComponent<TrailRenderer>();
        }
        
        // Play fly sound
        if (flySound != null)
        {
            audioSource.PlayOneShot(flySound);
        }
        
        // Destroy after lifetime
        Destroy(gameObject, lifetime);
    }
    
    public void Initialize(float projectileDamage, float projectileRange, float projectileSpeed)
    {
        damage = projectileDamage;
        range = projectileRange;
        speed = projectileSpeed;
        
        // Set initial velocity
        velocity = transform.forward * speed;
        
        // Add gravity if enabled
        if (useGravity)
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.useGravity = true;
            }
        }
    }
    
    private void Update()
    {
        if (hasHit)
            return;
            
        // Check range
        if (Vector3.Distance(startPosition, transform.position) > range)
        {
            DestroyProjectile();
            return;
        }
        
        // Update position with gravity
        if (useGravity)
        {
            velocity.y -= gravity * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;
            
            // Update rotation to face movement direction
            if (velocity.magnitude > 0.1f)
            {
                transform.rotation = Quaternion.LookRotation(velocity);
            }
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (hasHit)
            return;
            
        // Check if we can hit this object
        if (((1 << other.gameObject.layer) & hitLayers) == 0)
            return;
            
        HandleHit(other.gameObject, other.ClosestPoint(transform.position));
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit)
            return;
            
        // Check if we can hit this object
        if (((1 << collision.gameObject.layer) & hitLayers) == 0)
            return;
            
        HandleHit(collision.gameObject, collision.contacts[0].point);
    }
    
    private void HandleHit(GameObject hitObject, Vector3 hitPoint)
    {
        hasHit = true;
        
        // Play hit sound
        if (hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
        
        // Create hit effect
        if (hitEffect != null)
        {
            GameObject effect = Instantiate(hitEffect, hitPoint, Quaternion.identity);
            Destroy(effect, 2f);
        }
        
        // Check if we hit a rabbit
        RabbitBehavior rabbit = hitObject.GetComponent<RabbitBehavior>();
        if (rabbit != null)
        {
            // Calculate damage based on hit location
            float finalDamage = CalculateDamage(hitObject, hitPoint);
            
            // Apply damage to rabbit
            rabbit.TakeDamage(finalDamage, hitPoint);
            
            // Add score
            GameManager.Instance.AddScore(5);
            
            // Check for headshot bonus
            if (IsHeadshot(hitObject, hitPoint))
            {
                GameManager.Instance.AddScore(2);
            }
        }
        
        // Invoke hit event
        OnHit?.Invoke(hitObject, hitPoint);
        
        // Destroy projectile if not penetrating
        if (!isPenetrating)
        {
            DestroyProjectile();
        }
    }
    
    private float CalculateDamage(GameObject hitObject, Vector3 hitPoint)
    {
        float finalDamage = damage;
        
        // Check for headshot
        if (IsHeadshot(hitObject, hitPoint))
        {
            finalDamage *= 2f; // Double damage for headshot
        }
        
        // Check distance for damage falloff
        float distance = Vector3.Distance(startPosition, hitPoint);
        if (distance > range * 0.5f)
        {
            float falloff = 1f - ((distance - range * 0.5f) / (range * 0.5f));
            finalDamage *= Mathf.Max(0.5f, falloff);
        }
        
        return finalDamage;
    }
    
    private bool IsHeadshot(GameObject hitObject, Vector3 hitPoint)
    {
        // Check if hit point is near the top of the object (head area)
        Bounds bounds = hitObject.GetComponent<Collider>().bounds;
        float headHeight = bounds.center.y + bounds.size.y * 0.7f;
        
        return hitPoint.y > headHeight;
    }
    
    private void DestroyProjectile()
    {
        // Disable trail
        if (trailRenderer != null)
        {
            trailRenderer.enabled = false;
        }
        
        // Disable collider and rigidbody
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;
            
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;
        
        // Invoke destroyed event
        OnDestroyed?.Invoke();
        
        // Destroy after a short delay to allow effects to play
        Destroy(gameObject, 0.1f);
    }
    
    public void SetPenetrating(bool penetrating)
    {
        isPenetrating = penetrating;
    }
    
    public void SetGravity(bool useGrav)
    {
        useGravity = useGrav;
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = useGrav;
        }
    }
    
    public void SetHitLayers(LayerMask layers)
    {
        hitLayers = layers;
    }
}
