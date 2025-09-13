using System.Collections;
using UnityEngine;

public class Arrow : Projectile
{
    [Header("Arrow Settings")]
    public bool stickToSurfaces = true;
    public float stickForce = 10f;
    public GameObject arrowStuckPrefab;
    
    [Header("Arrow Physics")]
    public float airResistance = 0.98f;
    public float rotationSpeed = 5f;
    public bool useAdvancedPhysics = true;
    
    private bool isStuck = false;
    private Vector3 stuckPosition;
    private Quaternion stuckRotation;
    private Rigidbody arrowRigidbody;
    private Collider arrowCollider;
    
    protected override void Start()
    {
        base.Start();
        
        // Arrow-specific settings
        useGravity = true;
        isPenetrating = false;
        
        // Get components
        arrowRigidbody = GetComponent<Rigidbody>();
        arrowCollider = GetComponent<Collider>();
        
        // Setup arrow physics
        if (arrowRigidbody != null && useAdvancedPhysics)
        {
            arrowRigidbody.drag = 0.1f;
            arrowRigidbody.angularDrag = 0.5f;
        }
    }
    
    protected override void Update()
    {
        if (isStuck)
            return;
            
        base.Update();
        
        // Apply air resistance
        if (arrowRigidbody != null && useAdvancedPhysics)
        {
            arrowRigidbody.velocity *= airResistance;
        }
        
        // Rotate arrow to face movement direction
        if (arrowRigidbody != null && arrowRigidbody.velocity.magnitude > 0.1f)
        {
            Vector3 targetRotation = Quaternion.LookRotation(arrowRigidbody.velocity).eulerAngles;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(targetRotation), rotationSpeed * Time.deltaTime);
        }
    }
    
    protected override void HandleHit(GameObject hitObject, Vector3 hitPoint)
    {
        if (isStuck)
            return;
            
        // Check if we should stick to this surface
        if (stickToSurfaces && ShouldStickToSurface(hitObject))
        {
            StickToSurface(hitObject, hitPoint);
        }
        else
        {
            // Normal hit behavior
            base.HandleHit(hitObject, hitPoint);
        }
    }
    
    private bool ShouldStickToSurface(GameObject hitObject)
    {
        // Don't stick to rabbits (they should take damage)
        if (hitObject.GetComponent<RabbitBehavior>() != null)
            return false;
            
        // Don't stick to other projectiles
        if (hitObject.GetComponent<Projectile>() != null)
            return false;
            
        // Stick to terrain, trees, rocks, etc.
        return true;
    }
    
    private void StickToSurface(GameObject surface, Vector3 hitPoint)
    {
        isStuck = true;
        stuckPosition = hitPoint;
        stuckRotation = transform.rotation;
        
        // Disable physics
        if (arrowRigidbody != null)
        {
            arrowRigidbody.isKinematic = true;
            arrowRigidbody.velocity = Vector3.zero;
            arrowRigidbody.angularVelocity = Vector3.zero;
        }
        
        // Position arrow at hit point
        transform.position = hitPoint;
        
        // Parent to surface if it's a static object
        if (surface.isStatic)
        {
            transform.SetParent(surface.transform);
        }
        
        // Play stick sound
        if (hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
        
        // Create stuck arrow effect
        if (arrowStuckPrefab != null)
        {
            GameObject stuckArrow = Instantiate(arrowStuckPrefab, hitPoint, stuckRotation);
            if (surface.isStatic)
            {
                stuckArrow.transform.SetParent(surface.transform);
            }
        }
        
        // Disable collider to prevent further collisions
        if (arrowCollider != null)
        {
            arrowCollider.enabled = false;
        }
        
        // Invoke hit event
        OnHit?.Invoke(surface, hitPoint);
        
        // Destroy the flying arrow
        Destroy(gameObject, 0.1f);
    }
    
    public void SetStickToSurfaces(bool stick)
    {
        stickToSurfaces = stick;
    }
    
    public bool IsStuck()
    {
        return isStuck;
    }
    
    public Vector3 GetStuckPosition()
    {
        return stuckPosition;
    }
    
    public Quaternion GetStuckRotation()
    {
        return stuckRotation;
    }
    
    // Override to prevent destruction when stuck
    protected override void DestroyProjectile()
    {
        if (isStuck)
            return;
            
        base.DestroyProjectile();
    }
}
