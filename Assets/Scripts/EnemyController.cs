using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float patrolDistance = 0.8f;

    private float leftLimit;
    private float rightLimit;
    private int direction = 1;
    private bool isInitialized = false;

    private void Start()
    {
        // If not initialized externally by PlatformSpawner, initialize using current local position
        if (!isInitialized)
        {
            InitializePatrolBounds();
        }
    }

    /// <summary>
    /// Call this AFTER parenting and positioning the enemy on a platform.
    /// </summary>
    public void InitializePatrolBounds()
    {
        leftLimit = transform.localPosition.x - patrolDistance;
        rightLimit = transform.localPosition.x + patrolDistance;
        isInitialized = true;
    }

    private void Update()
    {
        if (!isInitialized) return;

        // Move relative to parent platform
        transform.Translate(Vector2.right * direction * moveSpeed * Time.deltaTime, Space.Self);

        if (transform.localPosition.x >= rightLimit)
        {
            direction = -1;
        }
        else if (transform.localPosition.x <= leftLimit)
        {
            direction = 1;
        }
    }
}