using UnityEngine;

public class FallingAsteroid : MonoBehaviour
{
    public float fallSpeed = 6f;
    public float rotationSpeed = 120f;
    public int damage = 1;

    void Start()
    {
        // Auto-destroy after 7 seconds if missed
        Destroy(gameObject, 7f);
    }

    void Update()
    {
        // Fall straight down
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Asteroid hits Player -> Calls TakeDamage on PlayerMovement
        if (collision.CompareTag("Player"))
        {
            PlayerMovement player = collision.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        // Asteroid hits Shield
        else if (collision.CompareTag("ProtectionWeapon"))
        {
            Destroy(gameObject);
        }
    }
}