using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 2.0f;
    [SerializeField] private float patrolDistance = 3.0f;

    private float startX;
    private int direction = 1;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        startX = transform.position.x;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Move horizontally
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        // Turn around at limits
        float leftLimit = startX - patrolDistance;
        float rightLimit = startX + patrolDistance;

        if (transform.position.x <= leftLimit)
        {
            direction = 1;
            if (spriteRenderer != null) spriteRenderer.flipX = false;
        }
        else if (transform.position.x >= rightLimit)
        {
            direction = -1;
            if (spriteRenderer != null) spriteRenderer.flipX = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Call player health / game over logic here
            Debug.Log("Player hit by enemy!");

            // Example player hit call if using GameManager
            // GameManager.instance.LoseLife();
        }
    }
}