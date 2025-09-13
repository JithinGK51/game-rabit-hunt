using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RabbitBehavior : MonoBehaviour
{
    [Header("Rabbit Settings")]
    public float health = 100f;
    public float maxHealth = 100f;
    public float speed = 2f;
    public float detectionRange = 15f;
    public float hidingRange = 5f;
    public bool isAlive = true;
    
    [Header("Movement")]
    public float wanderRadius = 20f;
    public float minWanderTime = 2f;
    public float maxWanderTime = 5f;
    public float hidingTime = 3f;
    public float panicSpeed = 4f;
    
    [Header("AI States")]
    public RabbitState currentState = RabbitState.Wandering;
    public float stateChangeTime = 0f;
    
    [Header("Audio")]
    public AudioClip[] rabbitSounds;
    public AudioClip hurtSound;
    public AudioClip deathSound;
    public AudioClip panicSound;
    
    [Header("Effects")]
    public GameObject bloodEffect;
    public GameObject deathEffect;
    public ParticleSystem panicParticles;
    
    // Components
    private NavMeshAgent navAgent;
    private Animator animator;
    private AudioSource audioSource;
    private Rigidbody rb;
    private Collider rabbitCollider;
    
    // Private variables
    private Vector3 startPosition;
    private Vector3 currentTarget;
    private float nextStateChange;
    private bool isPanicking = false;
    private float panicTimer = 0f;
    private List<GameObject> hidingSpots = new List<GameObject>();
    
    // Events
    public System.Action<RabbitBehavior> OnRabbitKilled;
    public System.Action<RabbitBehavior> OnRabbitHurt;
    
    public enum RabbitState
    {
        Wandering,
        Hiding,
        Panicking,
        Dead
    }
    
    private void Start()
    {
        InitializeComponents();
        SetupRabbit();
        StartCoroutine(RabbitAI());
    }
    
    private void InitializeComponents()
    {
        navAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        rabbitCollider = GetComponent<Collider>();
        
        if (navAgent == null)
            navAgent = gameObject.AddComponent<NavMeshAgent>();
            
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }
    
    private void SetupRabbit()
    {
        startPosition = transform.position;
        currentTarget = GetRandomWanderPoint();
        
        // Setup NavMeshAgent
        navAgent.speed = speed;
        navAgent.angularSpeed = 120f;
        navAgent.acceleration = 8f;
        navAgent.stoppingDistance = 0.5f;
        
        // Find hiding spots
        FindHidingSpots();
        
        // Set initial state
        ChangeState(RabbitState.Wandering);
    }
    
    private void FindHidingSpots()
    {
        // Find trees, rocks, and bushes for hiding
        GameObject[] trees = GameObject.FindGameObjectsWithTag("Tree");
        GameObject[] rocks = GameObject.FindGameObjectsWithTag("Rock");
        GameObject[] bushes = GameObject.FindGameObjectsWithTag("Bush");
        
        hidingSpots.AddRange(trees);
        hidingSpots.AddRange(rocks);
        hidingSpots.AddRange(bushes);
    }
    
    private IEnumerator RabbitAI()
    {
        while (isAlive)
        {
            switch (currentState)
            {
                case RabbitState.Wandering:
                    yield return StartCoroutine(WanderBehavior());
                    break;
                    
                case RabbitState.Hiding:
                    yield return StartCoroutine(HideBehavior());
                    break;
                    
                case RabbitState.Panicking:
                    yield return StartCoroutine(PanicBehavior());
                    break;
                    
                case RabbitState.Dead:
                    yield return null;
                    break;
            }
            
            yield return new WaitForSeconds(0.1f);
        }
    }
    
    private IEnumerator WanderBehavior()
    {
        float wanderTime = Random.Range(minWanderTime, maxWanderTime);
        float elapsedTime = 0f;
        
        while (elapsedTime < wanderTime && currentState == RabbitState.Wandering)
        {
            // Check if we reached the target
            if (Vector3.Distance(transform.position, currentTarget) < 1f)
            {
                currentTarget = GetRandomWanderPoint();
                navAgent.SetDestination(currentTarget);
            }
            
            // Randomly change direction
            if (Random.Range(0f, 1f) < 0.01f)
            {
                currentTarget = GetRandomWanderPoint();
                navAgent.SetDestination(currentTarget);
            }
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        // Decide next state
        if (Random.Range(0f, 1f) < 0.3f)
        {
            ChangeState(RabbitState.Hiding);
        }
        else
        {
            ChangeState(RabbitState.Wandering);
        }
    }
    
    private IEnumerator HideBehavior()
    {
        // Find nearest hiding spot
        GameObject nearestSpot = FindNearestHidingSpot();
        if (nearestSpot != null)
        {
            Vector3 hidePosition = GetHidingPosition(nearestSpot);
            navAgent.SetDestination(hidePosition);
            
            // Wait until we reach hiding spot
            while (Vector3.Distance(transform.position, hidePosition) > 1f && currentState == RabbitState.Hiding)
            {
                yield return null;
            }
            
            // Hide for a while
            yield return new WaitForSeconds(hidingTime);
        }
        
        // Return to wandering
        ChangeState(RabbitState.Wandering);
    }
    
    private IEnumerator PanicBehavior()
    {
        isPanicking = true;
        navAgent.speed = panicSpeed;
        
        // Play panic particles
        if (panicParticles != null)
        {
            panicParticles.Play();
        }
        
        // Play panic sound
        if (panicSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(panicSound);
        }
        
        // Run away randomly
        while (panicTimer < 3f && currentState == RabbitState.Panicking)
        {
            if (Vector3.Distance(transform.position, currentTarget) < 2f)
            {
                currentTarget = GetRandomWanderPoint();
                navAgent.SetDestination(currentTarget);
            }
            
            panicTimer += Time.deltaTime;
            yield return null;
        }
        
        // Return to normal
        isPanicking = false;
        navAgent.speed = speed;
        panicTimer = 0f;
        
        if (panicParticles != null)
        {
            panicParticles.Stop();
        }
        
        ChangeState(RabbitState.Wandering);
    }
    
    private Vector3 GetRandomWanderPoint()
    {
        Vector3 randomPoint = startPosition + Random.insideUnitSphere * wanderRadius;
        randomPoint.y = startPosition.y;
        
        // Ensure point is on NavMesh
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, wanderRadius, 1))
        {
            return hit.position;
        }
        
        return startPosition;
    }
    
    private GameObject FindNearestHidingSpot()
    {
        GameObject nearest = null;
        float nearestDistance = float.MaxValue;
        
        foreach (GameObject spot in hidingSpots)
        {
            if (spot == null) continue;
            
            float distance = Vector3.Distance(transform.position, spot.transform.position);
            if (distance < nearestDistance && distance < hidingRange)
            {
                nearestDistance = distance;
                nearest = spot;
            }
        }
        
        return nearest;
    }
    
    private Vector3 GetHidingPosition(GameObject hidingSpot)
    {
        // Get position behind the hiding spot
        Vector3 direction = (transform.position - hidingSpot.transform.position).normalized;
        return hidingSpot.transform.position + direction * 2f;
    }
    
    public void TakeDamage(float damage, Vector3 hitPoint)
    {
        if (!isAlive)
            return;
            
        health -= damage;
        
        // Play hurt sound
        if (hurtSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }
        
        // Create blood effect
        if (bloodEffect != null)
        {
            GameObject blood = Instantiate(bloodEffect, hitPoint, Quaternion.identity);
            Destroy(blood, 2f);
        }
        
        // Invoke hurt event
        OnRabbitHurt?.Invoke(this);
        
        // Check if dead
        if (health <= 0)
        {
            Die();
        }
        else
        {
            // Panic if not dead
            ChangeState(RabbitState.Panicking);
        }
    }
    
    private void Die()
    {
        isAlive = false;
        currentState = RabbitState.Dead;
        
        // Play death sound
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }
        
        // Create death effect
        if (deathEffect != null)
        {
            GameObject effect = Instantiate(deathEffect, transform.position, transform.rotation);
            Destroy(effect, 3f);
        }
        
        // Disable components
        if (navAgent != null)
            navAgent.enabled = false;
            
        if (rb != null)
            rb.isKinematic = true;
            
        if (rabbitCollider != null)
            rabbitCollider.enabled = false;
        
        // Play death animation
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }
        
        // Invoke death event
        OnRabbitKilled?.Invoke(this);
        
        // Destroy after delay
        Destroy(gameObject, 3f);
    }
    
    private void ChangeState(RabbitState newState)
    {
        if (currentState == newState)
            return;
            
        currentState = newState;
        stateChangeTime = Time.time;
        
        // Update animator
        if (animator != null)
        {
            animator.SetInteger("State", (int)newState);
        }
    }
    
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
        if (navAgent != null)
        {
            navAgent.speed = speed;
        }
    }
    
    public void Panic()
    {
        if (isAlive && currentState != RabbitState.Panicking)
        {
            ChangeState(RabbitState.Panicking);
        }
    }
    
    public bool IsAlive()
    {
        return isAlive;
    }
    
    public float GetHealth()
    {
        return health;
    }
    
    public float GetHealthPercentage()
    {
        return health / maxHealth;
    }
    
    private void OnDrawGizmosSelected()
    {
        // Draw detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        // Draw hiding range
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, hidingRange);
        
        // Draw wander radius
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(startPosition, wanderRadius);
        
        // Draw current target
        if (currentTarget != Vector3.zero)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(currentTarget, 0.5f);
        }
    }
}
