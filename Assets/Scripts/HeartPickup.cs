using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private ParticleSystem collectEffect;
    [SerializeField] private AudioClip collectSound;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player"))
            return;
        GameManager manager = GameManager.Instance;

        if (manager == null)
        {
            manager = FindFirstObjectByType<GameManager>();
        }

        if (manager == null)
        {
            Debug.LogError("HealthPickup: GameManager NOT FOUND in scene! Check Hierarchy or GameManager Awake().");
            return;
        }

        collected = true;
        manager.AddLife();
        if (collectEffect != null)
        {
            ParticleSystem effect = Instantiate(
                collectEffect,
                transform.position,
                Quaternion.identity
            );
            Destroy(effect.gameObject, effect.main.duration);
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            }

            Destroy(gameObject);
        }
    }
}