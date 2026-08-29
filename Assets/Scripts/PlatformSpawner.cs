using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    // =========================================================
    // PREFABS
    // =========================================================
    [Header("Prefabs")]
    [SerializeField] private GameObject platformPrefab;
    [SerializeField] private GameObject movingPlatformPrefab;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject healthPickupPrefab;
    [SerializeField] private GameObject enemyPrefab;

    // =========================================================
    // PLATFORM SETTINGS
    // =========================================================
    [Header("Platform Settings")]
    [SerializeField] private int platformCount = 15;
    [SerializeField] private float minX = -2.8f;
    [SerializeField] private float maxX = 5.8f;

    // =========================================================
    // MOVING PLATFORM
    // =========================================================
    [Header("Moving Platform Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float movingPlatformChance = 0.25f;

    // =========================================================
    // VERTICAL DISTANCE
    // =========================================================
    [Header("Vertical Distance")]
    [SerializeField] private float fixedYGap = 3.0f;
    [SerializeField] private float gapVariation = 0.25f;

    // =========================================================
    // HORIZONTAL DISTANCE
    // =========================================================
    [Header("Horizontal Distance")]
    [SerializeField] private float minXMove = 2.5f;
    [SerializeField] private float maxXMove = 4.0f;

    // =========================================================
    // PLATFORM OVERLAP PROTECTION
    // =========================================================
    [Header("Overlap Protection")]
    [SerializeField] private float minimumHorizontalSeparation = 2.0f;
    [SerializeField] private int maxPositionAttempts = 20;

    // =========================================================
    // COIN SETTINGS
    // =========================================================
    [Header("Coin Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float coinChance = 0.4f;
    [SerializeField] private float coinHeightOffset = 1.2f;

    // =========================================================
    // HEALTH SETTINGS
    // =========================================================
    [Header("Health Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float healthChance = 0.15f;
    [SerializeField] private float healthHeightOffset = 1.5f;

    // =========================================================
    // ENEMY SETTINGS
    // =========================================================
    [Header("Enemy Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float enemyChance = 0.4f;
    [SerializeField] private float enemyHeightOffset = 0.8f;
    [SerializeField] private float enemyXRandomOffset = 0.5f;

    // =========================================================
    // INFINITE SCROLL
    // =========================================================
    [Header("Infinite Scroll")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float spawnAheadDistance = 6f;
    [SerializeField] private float despawnBelowDistance = 4f;
    [SerializeField] private bool infiniteScroll = true;

    // =========================================================
    // PRIVATE VARIABLES
    // =========================================================
    private float currentY = 0f;
    private float lastX = 0f;
    private int lastDirection = 1;
    private bool lastWasMoving = false;
    private float camHalfHeight;

    private readonly List<GameObject> spawnedPlatforms = new List<GameObject>();

    // =========================================================
    // START
    // =========================================================
    private void Start()
    {
        if (platformPrefab == null)
        {
            Debug.LogError("PlatformSpawner: Platform Prefab is not assigned!");
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera != null)
        {
            camHalfHeight = mainCamera.orthographicSize;
        }

        InitializePlatforms();
    }

    // =========================================================
    // UPDATE
    // =========================================================
    private void Update()
    {
        if (!infiniteScroll || mainCamera == null)
            return;

        float camTop = mainCamera.transform.position.y + camHalfHeight;
        float camBottom = mainCamera.transform.position.y - camHalfHeight;

        while (currentY < camTop + spawnAheadDistance)
        {
            SpawnNextPlatform();
        }

        DespawnOldPlatforms(camBottom - despawnBelowDistance);
    }

    // =========================================================
    // INITIAL PLATFORMS
    // =========================================================
    private void InitializePlatforms()
    {
        ClearPlatforms();

        currentY = 0f;
        lastX = 0f;
        lastDirection = 1;
        lastWasMoving = false;

        // First platform (safe start platform without coins, health, or enemies)
        SpawnPlatformAt(0f, 0f, false, false, false);

        // Remaining platforms
        for (int i = 1; i < platformCount; i++)
        {
            SpawnNextPlatform();
        }
    }

    // =========================================================
    // SPAWN NEXT PLATFORM
    // =========================================================
    private void SpawnNextPlatform()
    {
        float newX = GetSafeNextX();
        float gap = fixedYGap + Random.Range(-gapVariation, gapVariation);
        gap = Mathf.Max(2.0f, gap);

        currentY += gap;

        // Moving platform selection
        bool isMoving = false;
        if (movingPlatformPrefab != null && !lastWasMoving)
        {
            isMoving = Random.value < movingPlatformChance;
        }

        // Item & Enemy Probabilities
        bool spawnEnemy = enemyPrefab != null && Random.value < enemyChance;
        bool spawnCoin = !spawnEnemy && coinPrefab != null && Random.value < coinChance;

        // Spawn Platform with Dynamic Elements
        SpawnPlatformAt(newX, currentY, spawnCoin, isMoving, spawnEnemy);

        lastX = newX;
        lastWasMoving = isMoving;
    }

    // =========================================================
    // SAFE X POSITION
    // =========================================================
    private float GetSafeNextX()
    {
        float bestX = lastX;
        int newDirection = Random.value < 0.5f ? -lastDirection : lastDirection;

        for (int attempt = 0; attempt < maxPositionAttempts; attempt++)
        {
            float move = Random.Range(minXMove, maxXMove);
            float candidateX = lastX + newDirection * move;

            candidateX = Mathf.Clamp(candidateX, minX, maxX);

            if (Mathf.Abs(candidateX - lastX) < minimumHorizontalSeparation)
            {
                newDirection = -newDirection;
                continue;
            }

            bestX = candidateX;
            lastDirection = newDirection;
            return bestX;
        }

        float fallbackDirection = lastX < (minX + maxX) / 2f ? 1f : -1f;
        float fallbackX = lastX + fallbackDirection * minimumHorizontalSeparation;

        fallbackX = Mathf.Clamp(fallbackX, minX, maxX);
        lastDirection = fallbackDirection > 0 ? 1 : -1;

        return fallbackX;
    }

    // =========================================================
    // SPAWN PLATFORM
    // =========================================================
    private void SpawnPlatformAt(float x, float y, bool spawnCoin, bool isMoving, bool spawnEnemy)
    {
        Vector3 position = new Vector3(x, y, 0f);

        GameObject prefabToUse = isMoving && movingPlatformPrefab != null
            ? movingPlatformPrefab
            : platformPrefab;

        if (prefabToUse == null)
            return;

        GameObject platform = Instantiate(prefabToUse, position, Quaternion.identity);

        platform.transform.SetParent(transform, true);
        platform.transform.position = position;

        spawnedPlatforms.Add(platform);

        Collider2D platformCollider = platform.GetComponent<Collider2D>();
        float platformTopY = platformCollider != null ? platformCollider.bounds.max.y : y;

        // ENEMY ALLOCATION
        if (spawnEnemy && enemyPrefab != null)
        {
            float enemyX = x + Random.Range(-enemyXRandomOffset, enemyXRandomOffset);
            enemyX = Mathf.Clamp(enemyX, minX, maxX);

            Vector3 enemyPosition = new Vector3(enemyX, platformTopY + enemyHeightOffset, -0.1f);

            GameObject enemy = Instantiate(enemyPrefab, enemyPosition, Quaternion.identity);
            enemy.transform.SetParent(platform.transform, true);
        }

        // COIN
        if (spawnCoin && coinPrefab != null && !spawnEnemy)
        {
            Vector3 coinPosition = new Vector3(x, platformTopY + coinHeightOffset, 0f);

            GameObject coin = Instantiate(coinPrefab, coinPosition, Quaternion.identity);
            coin.transform.SetParent(platform.transform, true);
        }

        // HEALTH PICKUP
        if (healthPickupPrefab != null && Random.value < healthChance && !spawnEnemy && !spawnCoin)
        {
            Vector3 healthPosition = new Vector3(x, platformTopY + healthHeightOffset, 0f);

            GameObject health = Instantiate(healthPickupPrefab, healthPosition, Quaternion.identity);
            health.transform.SetParent(platform.transform, true);
        }
    }

    // =========================================================
    // DESPAWN OLD PLATFORMS
    // =========================================================
    private void DespawnOldPlatforms(float belowY)
    {
        for (int i = spawnedPlatforms.Count - 1; i >= 0; i--)
        {
            GameObject platform = spawnedPlatforms[i];

            if (platform == null)
            {
                spawnedPlatforms.RemoveAt(i);
                continue;
            }

            if (platform.transform.position.y < belowY)
            {
                Destroy(platform);
                spawnedPlatforms.RemoveAt(i);
            }
        }
    }

    // =========================================================
    // CLEAR PLATFORMS
    // =========================================================
    private void ClearPlatforms()
    {
        for (int i = spawnedPlatforms.Count - 1; i >= 0; i--)
        {
            if (spawnedPlatforms[i] != null)
            {
                Destroy(spawnedPlatforms[i]);
            }
        }

        spawnedPlatforms.Clear();
    }

    // =========================================================
    // CHECKPOINT RESET
    // =========================================================
    public void ResetSpawner(Vector3 respawnPosition)
    {
        ClearPlatforms();

        currentY = respawnPosition.y;
        lastX = respawnPosition.x;
        lastDirection = 1;
        lastWasMoving = false;

        SpawnPlatformAt(respawnPosition.x, respawnPosition.y - 0.5f, false, false, false);

        for (int i = 1; i < platformCount; i++)
        {
            SpawnNextPlatform();
        }
    }

    // =========================================================
    // PUBLIC METHODS
    // =========================================================
    public float GetTopY()
    {
        return currentY;
    }

    public void SpawnMorePlatforms(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnNextPlatform();
        }
    }
}