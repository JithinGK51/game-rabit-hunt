using System.Collections;
using UnityEngine;

public class Gun : Weapon
{
    [Header("Gun Settings")]
    public GunType gunType;
    public int shotsPerTrigger = 2; // Double-barrel
    public float spreadAngle = 5f;
    public bool isAutomatic = false;
    
    [Header("Gun Components")]
    public Transform[] barrelPoints; // Multiple barrels
    public ParticleSystem[] muzzleFlashes;
    public GameObject shellCasingPrefab;
    public Transform ejectionPoint;
    
    [Header("Gun Audio")]
    public AudioClip[] fireSounds; // Multiple fire sounds for variety
    public AudioClip shellEjectSound;
    public AudioClip cockingSound;
    
    private int currentBarrel = 0;
    private bool isCocked = true;
    private float lastFireTime = 0f;
    
    public enum GunType
    {
        SingleBarrel,
        DoubleBarrel,
        PumpAction
    }
    
    protected override void Start()
    {
        base.Start();
        weaponType = WeaponType.Gun;
        weaponName = "Double-Barrel Shotgun";
        fireRate = 2f; // Faster than bow
        maxAmmo = 8; // Less ammo than bow
        currentAmmo = maxAmmo;
        gunType = GunType.DoubleBarrel;
        
        // Setup barrel points if not assigned
        if (barrelPoints == null || barrelPoints.Length == 0)
        {
            barrelPoints = new Transform[2];
            barrelPoints[0] = firePoint;
            
            // Create second barrel point
            GameObject secondBarrel = new GameObject("BarrelPoint2");
            secondBarrel.transform.SetParent(transform);
            secondBarrel.transform.position = firePoint.position + Vector3.right * 0.1f;
            barrelPoints[1] = secondBarrel.transform;
        }
        
        // Setup muzzle flashes
        if (muzzleFlashes == null || muzzleFlashes.Length == 0)
        {
            muzzleFlashes = new ParticleSystem[barrelPoints.Length];
            for (int i = 0; i < barrelPoints.Length; i++)
            {
                if (muzzleFlashes[i] == null)
                {
                    // Create default muzzle flash
                    GameObject flashObj = new GameObject("MuzzleFlash" + i);
                    flashObj.transform.SetParent(barrelPoints[i]);
                    flashObj.transform.localPosition = Vector3.zero;
                    
                    ParticleSystem flash = flashObj.AddComponent<ParticleSystem>();
                    SetupDefaultMuzzleFlash(flash);
                    muzzleFlashes[i] = flash;
                }
            }
        }
    }
    
    private void SetupDefaultMuzzleFlash(ParticleSystem flash)
    {
        var main = flash.main;
        main.duration = 0.1f;
        main.startLifetime = 0.1f;
        main.startSpeed = 5f;
        main.startSize = 0.2f;
        main.startColor = Color.yellow;
        
        var emission = flash.emission;
        emission.rateOverTime = 20;
        
        var shape = flash.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 15f;
    }
    
    public override void Fire()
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
        
        // Check fire rate
        if (Time.time - lastFireTime < 1f / fireRate)
            return;
        
        // Fire from current barrel
        FireFromBarrel(currentBarrel);
        
        // Switch to next barrel
        currentBarrel = (currentBarrel + 1) % barrelPoints.Length;
        
        // Use ammo
        currentAmmo--;
        GameManager.Instance.UseAmmo();
        OnAmmoChanged?.Invoke();
        
        lastFireTime = Time.time;
        
        // Check if need to reload
        if (currentAmmo <= 0)
        {
            StartReload();
        }
        
        OnWeaponFired?.Invoke();
    }
    
    private void FireFromBarrel(int barrelIndex)
    {
        if (barrelIndex >= barrelPoints.Length || barrelPoints[barrelIndex] == null)
            return;
        
        Transform barrelPoint = barrelPoints[barrelIndex];
        
        // Play muzzle flash
        if (barrelIndex < muzzleFlashes.Length && muzzleFlashes[barrelIndex] != null)
        {
            muzzleFlashes[barrelIndex].Play();
        }
        
        // Play fire sound
        PlayFireSound();
        
        // Eject shell casing
        EjectShellCasing();
        
        // Create projectiles with spread
        for (int i = 0; i < shotsPerTrigger; i++)
        {
            CreateProjectileWithSpread(barrelPoint);
        }
        
        // Cock the gun
        if (!isAutomatic)
        {
            StartCoroutine(CockGun());
        }
    }
    
    private void CreateProjectileWithSpread(Transform barrelPoint)
    {
        if (projectilePrefab == null)
            return;
        
        Vector3 spawnPosition = barrelPoint.position;
        Quaternion spawnRotation = barrelPoint.rotation;
        
        // Add spread
        Vector3 direction = barrelPoint.forward;
        float spread = Random.Range(-spreadAngle, spreadAngle);
        direction = Quaternion.Euler(0, spread, 0) * direction;
        
        // Create projectile
        GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.LookRotation(direction));
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        
        if (projectileScript != null)
        {
            projectileScript.Initialize(damage, range, projectileSpeed);
        }
        
        // Add physics
        Rigidbody projectileRb = projectile.GetComponent<Rigidbody>();
        if (projectileRb != null)
        {
            projectileRb.AddForce(direction * projectileSpeed, ForceMode.Impulse);
        }
    }
    
    private void PlayFireSound()
    {
        if (fireSounds != null && fireSounds.Length > 0 && audioSource != null)
        {
            AudioClip soundToPlay = fireSounds[Random.Range(0, fireSounds.Length)];
            audioSource.PlayOneShot(soundToPlay);
        }
        else if (fireSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(fireSound);
        }
    }
    
    private void EjectShellCasing()
    {
        if (shellCasingPrefab == null || ejectionPoint == null)
            return;
        
        // Create shell casing
        GameObject shell = Instantiate(shellCasingPrefab, ejectionPoint.position, ejectionPoint.rotation);
        
        // Add physics
        Rigidbody shellRb = shell.GetComponent<Rigidbody>();
        if (shellRb != null)
        {
            Vector3 ejectionForce = ejectionPoint.right + Vector3.up * 0.5f;
            shellRb.AddForce(ejectionForce * 3f, ForceMode.Impulse);
            shellRb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);
        }
        
        // Play ejection sound
        if (shellEjectSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shellEjectSound);
        }
        
        // Destroy shell after some time
        Destroy(shell, 5f);
    }
    
    private IEnumerator CockGun()
    {
        isCocked = false;
        
        // Play cocking sound
        if (cockingSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(cockingSound);
        }
        
        // Wait for cocking animation
        yield return new WaitForSeconds(0.3f);
        
        isCocked = true;
    }
    
    public override bool CanFire()
    {
        return base.CanFire() && isCocked && !isReloading;
    }
    
    public override void StartReload()
    {
        if (isReloading || currentAmmo == maxAmmo)
            return;
        
        isReloading = true;
        StartCoroutine(ReloadCoroutine());
    }
    
    protected override IEnumerator ReloadCoroutine()
    {
        // Play reload sound
        if (reloadSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }
        
        yield return new WaitForSeconds(reloadTime);
        
        currentAmmo = maxAmmo;
        isReloading = false;
        isCocked = true;
        currentBarrel = 0;
        
        OnAmmoChanged?.Invoke();
        OnWeaponReloaded?.Invoke();
    }
    
    public void PumpAction()
    {
        if (gunType == GunType.PumpAction)
        {
            StartCoroutine(CockGun());
        }
    }
    
    public int GetCurrentBarrel()
    {
        return currentBarrel;
    }
    
    public bool IsCocked()
    {
        return isCocked;
    }
    
    public float GetSpreadAngle()
    {
        return spreadAngle;
    }
    
    public void SetSpreadAngle(float angle)
    {
        spreadAngle = Mathf.Clamp(angle, 0f, 45f);
    }
}
