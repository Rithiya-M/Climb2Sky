using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private float damageCooldown = 1.0f;
    [SerializeField] private float bounceForce = 8.0f;

    private bool canDamage = true;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!canDamage) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // Check if player jumped on top of enemy
            ContactPoint2D contact = collision.GetContact(0);
            if (contact.normal.y < -0.5f)
            {
                // Player stomped enemy from above
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
                }

                Destroy(gameObject); // Destroy enemy on stomp
                return;
            }

            // Side collision: Damage Player
            DamagePlayer(collision.gameObject);
        }
    }

    private void DamagePlayer(GameObject playerObj)
    {
        if (GameManager.Instance == null) return;

        canDamage = false;

        PlayerMovement pm = playerObj.GetComponent<PlayerMovement>();
        if (pm != null)
        {
            pm.ResetVelocity();
        }

        GameManager.Instance.LoseLife();
        Invoke(nameof(ResetDamage), damageCooldown);
    }

    private void ResetDamage()
    {
        canDamage = true;
    }
}