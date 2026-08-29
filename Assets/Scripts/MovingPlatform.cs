using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Horizontal Movement")]
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private float moveDistance = 2f;

    private float startX;
    private int direction = 1;
    private Vector3 lastPosition;
    private Transform playerTransform;

    private void Start()
    {
        startX = transform.position.x;
        direction = Random.value < 0.5f ? -1 : 1;
        lastPosition = transform.position;
    }

    private void Update()
    {
        Vector3 position = transform.position;

        // Move platform
        position.x += direction * speed * Time.deltaTime;

        float leftLimit = startX - moveDistance;
        float rightLimit = startX + moveDistance;

        if (position.x <= leftLimit)
        {
            position.x = leftLimit;
            direction = 1;
        }
        else if (position.x >= rightLimit)
        {
            position.x = rightLimit;
            direction = -1;
        }

        transform.position = position;

        // Move player along with platform if standing on it
        if (playerTransform != null)
        {
            Vector3 platformDelta = transform.position - lastPosition;
            playerTransform.position += platformDelta;
        }

        lastPosition = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if player lands on top of the platform
        if (collision.gameObject.CompareTag("Player"))
        {
            // Verify collision is coming from above
            if (collision.contacts[0].normal.y < -0.5f)
            {
                playerTransform = collision.transform;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.transform == playerTransform)
            {
                playerTransform = null;
            }
        }
    }
}