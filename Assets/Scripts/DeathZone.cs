using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [Header("Death Settings")]
    [SerializeField] private float death = 0.5f;
    [SerializeField] private AudioClip sound;

    private bool canKill = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (!canKill)
            return;

        if (GameManager.Instance == null)
        {
            Debug.LogError("DeathZone: GameManager.Instance is NULL!");
            return;
        }

        // Don't kill player during respawn
        if (GameManager.Instance.IsRespawning())
            return;

        // Don't kill player after game over
        if (GameManager.Instance.IsGameOver())
            return;

        canKill = false;

        Debug.Log("PLAYER ENTERED DEATH ZONE - LIFE LOST");

        GameManager.Instance.LoseLife();

        // Allow death again after cooldown
        Invoke(nameof(EnableDeath), death);

        if(sound != null)
        {
            AudioSource.PlayClipAtPoint(sound,transform.position);
        }
    }

    private void EnableDeath()
    {
        canKill = true;

        Debug.Log("DEATH ZONE ENABLED");
    }
}

