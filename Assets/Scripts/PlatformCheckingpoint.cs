using UnityEngine;

public class PlatformCheckpoint : MonoBehaviour
{
    [Header("Respawn Settings")]
    [SerializeField] private float respawnOffsetY = 1.0f;

    [Header("Score Settings")]
    [SerializeField] private int platformScore = 1;
    private bool hasScored = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                if (GameManager.Instance == null)
                    return;

                if (!hasScored)
                {
                    hasScored = true;
                    GameManager.Instance.AddScore(platformScore);
                }

                Collider2D platformCollider = GetComponent<Collider2D>();
                Vector3 checkpointPosition;

                if (platformCollider != null)
                {
                    float topY = platformCollider.bounds.max.y;
                    checkpointPosition = new Vector3(
                        collision.transform.position.x,
                        topY + respawnOffsetY,
                        collision.transform.position.z
                    );
                }
                else
                {
                    checkpointPosition = transform.position + Vector3.up * respawnOffsetY;
                }

                GameManager.Instance.SetCheckpoint(checkpointPosition);
                break;
            }
        }
    }
}