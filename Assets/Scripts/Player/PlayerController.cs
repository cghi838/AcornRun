using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Assignment2: Chosen Concept 7 (Use Property Drawer with UI Toolkit)
    [Header("Movement")]
    [SpeedPair(nameof(runSpeed), 0f, 20f)]
    public float walkSpeed = 4f; // Speed for walk
    [HideInInspector]
    public float runSpeed = 8f; // Speed for Run
    public float rotationSpeed = 50f; // rotation speed
    public float jumpForce = 8f;

    // Jump anti-infinite
    public float groundCheckDistance = 0.3f;
    public LayerMask groundLayers = ~0;
    public float coyoteTime = 0.15f;
    public float jumpBufferTime = 0.12f;

    private bool isGrounded;
    private float coyoteCounter;
    private float jumpBufferCounter;

    // Assignment2: Chosen Concept 2 (UnityEngine/UnityEditor Attributes) implementation to enforce constraints in the Inspector
    [Header("Health")]
    [Range(10f, 20f)]
    public int maxHealth = 10; // max health point
    public int currentHealth { get; private set; } // player's Current health point
    // Assignment2: Chosen Concept 4 (Use Property Drawer with IMGUI)
    [Tooltip("Value must be between 1 and Max Health's value")]
    [RelativeTo(nameof(maxHealth))] // 1 <= healthItemAmount < maxHealth
    public int healthItemAmount = 2;

    [Header("Audio")]
    [SerializeField] private AudioSource walkSound; // Player walk sound

    private Vector2 moveInput;
    private Rigidbody rb;
    private float speed; // Speed for walk/run
    private List<IHealthObserver> healthObservers = new List<IHealthObserver>(); // Use chosen concept #6 (Observer Pattern)

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (walkSound == null) walkSound = GetComponent<AudioSource>(); // must have AudioSource to GetComponentInChildren
        if (walkSound != null) walkSound.Stop();
    }

    void Start()
    {
        speed = walkSpeed;
        currentHealth = Math.Max(1, maxHealth); // health must be at least 1
        InvokeHealthObservers(); // Use chosen concept #6 (Observer Pattern), notify health observers
    }

    // Update is called once per frame
    void Update()
    {
        // ADDED (ground check + timers)
        UpdateGrounded();

        // WASD-Key/ LeftRightUpDown-Key
        float moveX = Input.GetAxisRaw("Horizontal"); // Left / Right 
        float moveZ = Input.GetAxisRaw("Vertical"); // Forward / Backward
        moveInput = new Vector2(moveX, moveZ);
        // Sound play/stop by movement
        if (moveInput.sqrMagnitude > 1e-4f)
        {
            if (walkSound != null && !walkSound.isPlaying) walkSound.Play();
        }
        else
        {
            if (walkSound != null && walkSound.isPlaying) walkSound.Stop();
        }

        // Run (LeftShift-key)
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        if (isRunning) speed = runSpeed;        // RunSpeed
        else speed = walkSpeed;       // WalkSpeed

        // Jump (Space-key)
        // ADDED (jump buffer + coyote time, prevents infinite jumping)
        if (Input.GetKeyDown(KeyCode.Space))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            DoJump();
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }
    }

    // For rotation, the code from this site, https://docs.unity3d.com/ScriptReference/Rigidbody.MoveRotation.html, is modified and used.
    private void FixedUpdate()
    {
        if (rb == null) return;

        // Move forward/backward (Rigidbody)
        if (Mathf.Abs(moveInput.y) > 1e-4f)
        {
            Vector3 forwardMove = transform.forward * (moveInput.y * speed * Time.fixedDeltaTime);
            rb.MovePosition(rb.position + forwardMove);
        }
        // Move left/right (Rigidbody)
        if (Mathf.Abs(moveInput.x) > 1e-4f)
        {
            float yaw = Mathf.Sign(moveInput.x) * rotationSpeed * Time.fixedDeltaTime;
            Quaternion delta = Quaternion.Euler(0f, yaw, 0f);
            rb.MoveRotation(rb.rotation * delta);
        }
        // Debug.Log("transform.position: " + transform.position);
        // Debug.Log("transform.rotation: " + transform.rotation);
    }

    private void UpdateGrounded()
    {
        Vector3 origin = transform.position + Vector3.up * 0.05f;
        isGrounded = Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundLayers);

        if (isGrounded) coyoteCounter = coyoteTime;
        else coyoteCounter -= Time.deltaTime;
    }

 
    private void DoJump()
    {
        if (rb == null) return;

        // Jump updates y velocity
        Vector3 v = rb.velocity;
        v.y = jumpForce;
        rb.velocity = v;
    }

    private void Jump()
    {
        if (rb == null) return;

        // Jump updates y velocity
        Vector3 v = rb.velocity;
        v.y = jumpForce;
        rb.velocity = v;
    }

    // Use chosen concept #2 (UnityEvent), called from ItemPickup
    public void OnHealthItemPickup()
    {
        currentHealth = (int)Mathf.Min(currentHealth + healthItemAmount, maxHealth);
        InvokeHealthObservers(); // Use chosen concept #6 (Observer Pattern), notify health observers
    }

    public void TakeDamage(int damageToTake)
    {
        Debug.Log($"[Player] TakeDamage({damageToTake}) ENTER - currentHealth={currentHealth}, maxHealth={maxHealth}");

        if (currentHealth <= 0f) return;      // If you're already dead, ignore it
        int dmg = Math.Max(0, damageToTake);  // Negative input guard
        currentHealth = Math.Clamp(currentHealth - dmg, 0, maxHealth);
        InvokeHealthObservers(); // Use chosen concept #6 (Observer Pattern), notify health observers
    }

    // Use chosen concept #6 (Observer Pattern)
    public void AddHealthObserver(IHealthObserver o)
    {
        healthObservers.Add(o);
    }

    // Use chosen concept #6 (Observer Pattern)
    public void RemoveHealthObserver(IHealthObserver o)
    {
        healthObservers.Remove(o);
    }

    // Use chosen concept #6 (Observer Pattern)
    void InvokeHealthObservers()
    {
        foreach (IHealthObserver observer in healthObservers)
        {
            observer.OnHealthChanged(currentHealth);
        }
    }
}