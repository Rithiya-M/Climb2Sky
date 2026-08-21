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

    private Rigidbody2D rb;
    private Animator anim;
    private AudioSource audioSource;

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

        rb.freezeRotation = true;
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
        isGrounded = Physics2D.OverlapBox(
            groundCheck.position,
            new Vector2(0.9f, 0.2f),
            0f,
            groundLayer
        );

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
            anim.SetBool(
                "isRunning",
                horizontalInput != 0
            );
        }

        // JUMP
        if (Input.GetButtonDown("Jump")
            && coyoteTimeCounter > 0f)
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
        if (jumpSound != null
            && audioSource != null)
        {
            audioSource.PlayOneShot(jumpSound);
        }

        // JUMP PARTICLES
        if (jumpEffect != null)
        {
            jumpEffect.Play();
        }

        // JUMP ANIMATION
        if (anim != null)
        {
            //anim.SetTrigger("takeOff");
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
    public void ResetVelocity()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}