using UnityEngine;
using UnityEngine.AI;
using System;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{
    [SerializeField] private AudioSource hitSound;
    [SerializeField] private ParticleSystem hitSparkPrefab;

    public Animator animator;
    public NavMeshAgent agent;
    public Transform target;

    // Assignment2: Chosen Concept 2 (UnityEngine/UnityEditor Attributes) implementation to enforce constraints in the Inspector
    [Header("Health")]
    [Range(10f, 20f)]
    public int maxHealth = 10; // Enemy's MaxHealth
    public int currentHealth { get; private set; } // Enemy's Current health point
    // Assignment2: Chosen Concept 4 (Use Property Drawer with IMGUI)
    [Tooltip("Value must be between 1 and Max Health's value")]
    [RelativeTo(nameof(maxHealth))] // 1 <= damage < maxHealth
    public int damage = 2;

    public bool isDead { get; private set; }

    public LayerMask hitMask;
    public float hitCooldown = 1.0f;    // Interval (in seconds) between consecutive shots to the same target(player)
    public float moveSpeed = 20f; // Movement speed
    public float sightRadius = 60f;     // If player is close enough(within sightRadius), enemy will follow the target
    public float stopDistance = 7.5f; // Distance to stop when too close (to avoid overlap)

    private const float MOVE_AFTER_HIT_MAX_DURATION = .5f; // Maximum duration for move after hit effect
    private bool moveAfterHit = false;
    private Vector3 moveFrom;
    private Vector3 moveTo;
    private float moveDuration = 0f;
    private float minDistance = 2f; // Minimum distance to move away from enemy
    private float lastHitTime;

    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        if (agent.enabled)
        {
            StopMovement();
        }
    }

    void FixedUpdate()
    {
        if (moveAfterHit) MoveAfterHit();

        if (!agent.enabled) return;
        if (target == null)
        {
            StopMovement();
            return;
        }

        Vector3 toTargetDistance = (target.position - transform.position);
        if (toTargetDistance.magnitude < sightRadius)
        {
            StartMovement();
            agent.SetDestination(target.position);
        }
        else
        {
            StopMovement();
        }
    }

    void OnCollisionEnter(Collision other)
    {
        // if enemy collides with non-player object, ignore it
        if ((hitMask.value & (1 << other.gameObject.layer)) == 0) return;

        // cooldown
        if (Time.time - lastHitTime < hitCooldown) return;

        // get player controller from collided object
        var pc = other.collider.GetComponentInParent<PlayerController>();
        if (pc == null) return;
        pc.TakeDamage(damage);
        lastHitTime = Time.time;

        // Hit Spark
        SpawnHitSpark(other);

        // bouncing enemy off when hit
        moveFrom = transform.position;
        moveTo = transform.position + -gameObject.transform.forward.normalized * moveSpeed * minDistance;
        moveTo.y = moveFrom.y; // keep same height  

        if (agent.enabled) StopMovement();
        moveAfterHit = true;
        moveDuration = 0f;
    }

    private void SpawnHitSpark(Collision collision)
    {
        if (hitSparkPrefab == null) return;

        // Get the transform of the collided object (e.g., Player)
        Transform otherT = collision.transform;
        // Compute the midpoint between this Enemy and the collided object
        Vector3 mid = (transform.position + otherT.position) * 0.5f;
        // Raise the spawn position to chest height (Adjust the Y offset (0.8 ~ 1.4))
        Vector3 spawnPos = mid + Vector3.up * 1.1f;

        // Direction from Enemy to the other object
        Vector3 dir = (otherT.position - transform.position);
        // Fallback direction in case both objects overlap exactly
        if (dir.sqrMagnitude < 1e-6f) dir = transform.forward;

        ParticleSystem spark = Instantiate(
            hitSparkPrefab,
            spawnPos,
            Quaternion.LookRotation(dir.normalized, Vector3.up)
        );

        spark.Play();
        // Hit sound play
        if (hitSound != null)
        {
            hitSound.PlayOneShot(hitSound.clip);
        }
        Destroy(spark.gameObject, 1.0f);
    }

    private void MoveAfterHit()
    {
        if (moveDuration >= MOVE_AFTER_HIT_MAX_DURATION)
        {
            moveAfterHit = false;
            agent.isStopped = false;
            return;
        }
        moveDuration += Time.deltaTime;
        // https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Vector3.Lerp.html
        Vector3 pos = Vector3.Lerp(moveFrom, moveTo, moveDuration);
        transform.position = pos;//.MovePosition(pos); 
    }

    public void TakeDamage(int damageToTake)
    {
        if (isDead) return;                 // If you're already dead, ignore it
        int dmg = Math.Max(0, damageToTake);  // Negative input guard
        currentHealth = Math.Clamp(currentHealth - dmg, 0, maxHealth);
        Debug.Log("Enemy Hit! Current Enemy HP = " + currentHealth);
        if (currentHealth <= 0f) Die();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        Destroy(gameObject);
    }

    public void StartMovement()
    {
        if (agent != null) agent.isStopped = false;
        //if (runSound != null && !runSound.isPlaying) runSound.Play();
    }

    public void StopMovement()
    {
        if (agent != null) agent.isStopped = true;
        //if (runSound != null && runSound.isPlaying) runSound.Stop();
    }
}
