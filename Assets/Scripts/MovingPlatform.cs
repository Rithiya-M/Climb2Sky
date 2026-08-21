using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 2f;
    public float minX = -2.8f; // Idhu unnga spawner-la irukka minX
    public float maxX = 5.8f;  // Idhu unnga spawner-la irukka maxX

    private int direction = 1;

    void Update()
    {
        // Platform-a move panrom
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        // Border-a thottathum direction-a mathurom (Bounce effect)
        if (transform.position.x >= maxX)
        {
            direction = -1;
        }
        else if (transform.position.x <= minX)
        {
            direction = 1;
        }
    }
}