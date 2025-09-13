using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    public string weaponName;
    public WeaponType weaponType;
    public float damage = 100f;
    public float range = 100f;
    public float fireRate = 1f;
    public int maxAmmo = 10;
    public int currentAmmo;
    public float reloadTime = 2f;
    
    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 50f;
    
    [Header("Audio")]
    public AudioClip fireSound;
    public AudioClip reloadSound;
    public AudioClip emptySound;
    
    [Header("Effects")]
    public ParticleSystem muzzleFlash;
    public GameObject hitEffect;
    
    // Protected variables for derived classes
    protected bool canFire = true;
    protected bool isReloading = false;
    protected AudioSource audioSource;
    protected Camera playerCamera;
    
    // Events
    public System.Action OnWeaponFired;
    public System.Action OnWeaponReloaded;
    public System.Action OnAmmoChanged;
    
    public enum WeaponType
    {
        Bow,
        Gun
    }
    
    protected virtual void Start()
    {
        currentAmmo = maxAmmo;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
            
        playerCamera = Camera.main;
        if (playerCamera == null)
            playerCamera = FindObjectOfType<Camera>();
    }
    
    public virtual bool CanFire()
    {
        return canFire && currentAmmo > 0 && !isReloading;
    }
    
    public virtual void Fire()
    {
        if (!CanFire())
        {
            if (currentAmmo <= 0)
            {
                PlayEmptySound();
                StartReload();
            }
            return;
        }
        
        // Use ammo
        currentAmmo--;
        GameManager.Instance.UseAmmo();
        OnAmmoChanged?.Invoke();
        
        // Play effects
        PlayFireEffects();
        
        // Create projectile
        CreateProjectile();
        
        // Fire rate cooldown
        StartCoroutine(FireCooldown());
        
        OnWeaponFired?.Invoke();
    }
    
    protected virtual void CreateProjectile()
    {
        if (projectilePrefab == null || firePoint == null)
            return;
            
        Vector3 spawnPosition = firePoint.position;
        Quaternion spawnRotation = firePoint.rotation;
        
        // Adjust rotation based on camera direction
        if (playerCamera != null)
        {
            Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
            spawnRotation = Quaternion.LookRotation(ray.direction);
        }
        
        GameObject projectile = Instantiate(projectilePrefab, spawnPosition, spawnRotation);
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        
        if (projectileScript != null)
        {
            projectileScript.Initialize(damage, range, projectileSpeed);
        }
    }
    
    protected virtual void PlayFireEffects()
    {
        // Muzzle flash
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }
        
        // Fire sound
        if (fireSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(fireSound);
        }
    }
    
    protected virtual void PlayEmptySound()
    {
        if (emptySound != null && audioSource != null)
        {
            audioSource.PlayOneShot(emptySound);
        }
    }
    
    public virtual void StartReload()
    {
        if (isReloading || currentAmmo == maxAmmo)
            return;
            
        isReloading = true;
        StartCoroutine(ReloadCoroutine());
    }
    
    protected virtual IEnumerator ReloadCoroutine()
    {
        // Play reload sound
        if (reloadSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }
        
        yield return new WaitForSeconds(reloadTime);
        
        currentAmmo = maxAmmo;
        isReloading = false;
        OnAmmoChanged?.Invoke();
        OnWeaponReloaded?.Invoke();
    }
    
    protected virtual IEnumerator FireCooldown()
    {
        canFire = false;
        yield return new WaitForSeconds(1f / fireRate);
        canFire = true;
    }
    
    public virtual void Reload()
    {
        StartReload();
    }
    
    public virtual int GetCurrentAmmo()
    {
        return currentAmmo;
    }
    
    public virtual int GetMaxAmmo()
    {
        return maxAmmo;
    }
    
    public virtual bool IsReloading()
    {
        return isReloading;
    }
    
    public virtual float GetReloadProgress()
    {
        if (!isReloading)
            return 1f;
            
        // This would need to be implemented with a timer
        return 0.5f; // Placeholder
    }
}
