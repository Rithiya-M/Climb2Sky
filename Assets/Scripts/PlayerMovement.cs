using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public LayerMask groundLayer;

    [Header("Audio & Effects")]
    public AudioClip jumpSound;
    public ParticleSystem jumpEffect;
    public ParticleSystem landingDust;

    [Header("Health & Damage")]
    public int maxHealth = 3;
    public int currentHealth = 3;
    public Color flashColor = Color.red;
    public float flashDuration = 0.15f;
    public int flashCount = 3;

    private Rigidbody2D rb;
    private Animator anim;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;

    private bool isGrounded;
    private bool wasGrounded;
    private float horizontalInput;

    // Coyote Time
    private float coyoteTime = 0.2f;
    private float coyoteTimeCounter;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.freezeRotation = true;
        currentHealth = maxHealth;
    }

    void Update()
    {
        // LEFT / RIGHT INPUT
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // FLIP PLAYER
        if (horizontalInput > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (horizontalInput < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        // GROUND CHECK
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapBox(
                groundCheck.position,
                new Vector2(0.9f, 0.2f),
                0f,
                groundLayer
            );
        }

        // LANDING EFFECT
        if (!wasGrounded && isGrounded)
        {
            if (landingDust != null)
            {
                landingDust.Play();
            }
        }

        wasGrounded = isGrounded;

        // COYOTE TIME
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;

            if (anim != null)
            {
                anim.SetBool("isJumping", false);
            }
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;

            if (anim != null)
            {
                anim.SetBool("isJumping", true);
            }
        }

        // RUN ANIMATION
        if (anim != null)
        {
            anim.SetBool("isRunning", horizontalInput != 0);
        }

        // JUMP
        if (Input.GetButtonDown("Jump") && coyoteTimeCounter > 0f)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        // PLAYER MOVEMENT
        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );
    }

    void Jump()
    {
        // APPLY JUMP FORCE
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce
        );

        coyoteTimeCounter = 0f;

        // JUMP SOUND
        if (jumpSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(jumpSound);
        }

        // JUMP PARTICLES
        if (jumpEffect != null)
        {
            jumpEffect.Play();
        }
    }

    public void TakeDamage(int damageAmount)
    {
        // Reduce lives
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Asteroid hit player! Remaining Lives: " + currentHealth);

        // Play hit flash visual feedback
        if (spriteRenderer != null)
        {
            StartCoroutine(FlashRoutine());
        }

        // Check if player ran out of lives
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator FlashRoutine()
    {
        Color originalColor = spriteRenderer.color;

        for (int i = 0; i < flashCount; i++)
        {
            spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(flashDuration);
        }
    }

    void Die()
    {
        Debug.Log("Player Died!");
        ResetVelocity();
    }

    public void ResetVelocity()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(
                groundCheck.position,
                new Vector3(0.9f, 0.2f, 0f)
            );
        }
    }
}