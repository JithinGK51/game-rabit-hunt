using System.Collections;
using UnityEngine;

public class Bow : Weapon
{
    [Header("Bow Settings")]
    public float drawStrength = 1f;
    public float maxDrawStrength = 3f;
    public float aimSpeed = 2f;
    public bool isAiming = false;
    public bool isDrawn = false;
    
    [Header("Bow Components")]
    public Transform bowString;
    public Transform arrowRest;
    public GameObject arrowPrefab;
    public LineRenderer bowStringRenderer;
    
    [Header("Bow Audio")]
    public AudioClip drawSound;
    public AudioClip releaseSound;
    public AudioClip aimSound;
    
    private float currentDrawStrength = 0f;
    private GameObject currentArrow;
    private Vector3 originalBowStringPosition;
    private bool isReloadingArrow = false;
    
    protected override void Start()
    {
        base.Start();
        weaponType = WeaponType.Bow;
        weaponName = "Hunting Bow";
        fireRate = 0.5f; // Slower than gun
        maxAmmo = 20; // More arrows than bullets
        currentAmmo = maxAmmo;
        
        if (bowString != null)
            originalBowStringPosition = bowString.position;
            
        // Setup bow string renderer
        if (bowStringRenderer != null)
        {
            bowStringRenderer.positionCount = 2;
            bowStringRenderer.startWidth = 0.05f;
            bowStringRenderer.endWidth = 0.05f;
        }
        
        // Load first arrow
        LoadArrow();
    }
    
    public void ToggleAim()
    {
        isAiming = !isAiming;
        
        if (isAiming)
        {
            StartAiming();
        }
        else
        {
            StopAiming();
        }
        
        // Play aim sound
        if (aimSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(aimSound);
        }
    }
    
    private void StartAiming()
    {
        // Zoom in camera slightly
        if (playerCamera != null)
        {
            // This would be implemented with camera zoom
        }
        
        // Start drawing animation
        StartCoroutine(DrawBow());
    }
    
    private void StopAiming()
    {
        // Reset camera
        if (playerCamera != null)
        {
            // Reset camera zoom
        }
        
        // Release arrow if drawn
        if (isDrawn)
        {
            ReleaseArrow();
        }
        
        // Reset bow string
        ResetBowString();
    }
    
    private IEnumerator DrawBow()
    {
        isDrawn = true;
        currentDrawStrength = 0f;
        
        while (isAiming && currentDrawStrength < maxDrawStrength)
        {
            currentDrawStrength += Time.deltaTime * drawStrength;
            
            // Animate bow string
            if (bowString != null)
            {
                Vector3 newPosition = originalBowStringPosition + Vector3.back * (currentDrawStrength * 0.5f);
                bowString.position = newPosition;
            }
            
            // Update bow string renderer
            UpdateBowStringRenderer();
            
            yield return null;
        }
        
        // Max draw reached
        if (currentDrawStrength >= maxDrawStrength)
        {
            // Auto-release after max draw
            ReleaseArrow();
        }
    }
    
    private void ReleaseArrow()
    {
        if (!isDrawn || currentArrow == null)
            return;
            
        // Calculate arrow velocity based on draw strength
        float arrowSpeed = projectileSpeed * (currentDrawStrength / maxDrawStrength);
        
        // Fire the arrow
        FireArrow(arrowSpeed);
        
        // Reset bow
        isDrawn = false;
        currentDrawStrength = 0f;
        ResetBowString();
        
        // Play release sound
        if (releaseSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(releaseSound);
        }
        
        // Start reloading arrow
        StartCoroutine(ReloadArrow());
    }
    
    private void FireArrow(float speed)
    {
        if (currentArrow == null)
            return;
            
        // Detach arrow from bow
        currentArrow.transform.parent = null;
        
        // Add physics to arrow
        Rigidbody arrowRb = currentArrow.GetComponent<Rigidbody>();
        if (arrowRb != null)
        {
            arrowRb.isKinematic = false;
            
            // Calculate direction
            Vector3 direction = playerCamera.transform.forward;
            
            // Add some randomness for realism
            direction += Random.insideUnitSphere * 0.05f;
            direction.Normalize();
            
            // Apply force
            arrowRb.AddForce(direction * speed, ForceMode.Impulse);
            
            // Add rotation for arrow flight
            arrowRb.AddTorque(direction * 10f, ForceMode.Impulse);
        }
        
        // Setup arrow as projectile
        Arrow arrowScript = currentArrow.GetComponent<Arrow>();
        if (arrowScript != null)
        {
            arrowScript.Initialize(damage, range, speed);
        }
        
        currentArrow = null;
    }
    
    private void ResetBowString()
    {
        if (bowString != null)
        {
            bowString.position = originalBowStringPosition;
        }
        
        UpdateBowStringRenderer();
    }
    
    private void UpdateBowStringRenderer()
    {
        if (bowStringRenderer != null && bowString != null)
        {
            // Update bow string visual representation
            bowStringRenderer.SetPosition(0, transform.position + Vector3.up * 0.5f);
            bowStringRenderer.SetPosition(1, bowString.position);
        }
    }
    
    private IEnumerator ReloadArrow()
    {
        isReloadingArrow = true;
        
        // Wait a bit before loading new arrow
        yield return new WaitForSeconds(0.5f);
        
        LoadArrow();
        isReloadingArrow = false;
    }
    
    private void LoadArrow()
    {
        if (arrowPrefab == null || arrowRest == null)
            return;
            
        // Create new arrow
        currentArrow = Instantiate(arrowPrefab, arrowRest.position, arrowRest.rotation, arrowRest);
        
        // Disable physics until fired
        Rigidbody arrowRb = currentArrow.GetComponent<Rigidbody>();
        if (arrowRb != null)
        {
            arrowRb.isKinematic = true;
        }
    }
    
    public override bool CanFire()
    {
        return base.CanFire() && isAiming && isDrawn && !isReloadingArrow;
    }
    
    public override void Fire()
    {
        // Bow fires automatically when released
        // This method is mainly for input handling
        if (isAiming && !isDrawn)
        {
            StartAiming();
        }
    }
    
    public bool IsAiming()
    {
        return isAiming;
    }
    
    public bool IsDrawn()
    {
        return isDrawn;
    }
    
    public float GetDrawStrength()
    {
        return currentDrawStrength / maxDrawStrength;
    }
}
