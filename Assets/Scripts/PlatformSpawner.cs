using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    // ─────────────────────────────
    // PREFABS
    // ─────────────────────────────
    [Header("Prefabs")]
    public GameObject platformPrefab;
    public GameObject movingPlatformPrefab;
    public GameObject coinPrefab;
    public GameObject healthPickupPrefab;

    // ─────────────────────────────
    // PLATFORM SETTINGS
    // ─────────────────────────────
    [Header("Platform Settings")]
    public int platformCount = 15;
    public float minX = -2.8f;
    public float maxX = 5.8f;

    [Header("Moving Platform Settings")]
    [Range(0f, 1f)]
    public float movingPlatformChance = 0.3f;

    // ─────────────────────────────
    // FIXED DISTANCE SYSTEM 
    // ─────────────────────────────
    [Header("Platform Distance (IMPORTANT)")]
    public float fixedYGap = 3f;
    public float gapVariation = 0.3f;

    // ─────────────────────────────
    // ZIG-ZAG SETTINGS
    // ─────────────────────────────
    [Header("Zig-Zag Settings")]
    [Range(0f, 1f)]
    public float zigzagBias = 0.9f;
    [Range(0.2f, 5f)]
    public float minXMove = 1.2f;
    [Range(1f, 10f)]
    public float maxXMove = 2.2f;

    // ─────────────────────────────
    // COIN SETTINGS
    // ─────────────────────────────
    [Header("Coin Settings")]
    [Range(0f, 1f)]
    public float coinChance = 0.4f;
    public float coinHeightOffset = 1.2f;

    // ─────────────────────────────
    // HEALTH SETTINGS
    // ─────────────────────────────
    [Header("Health Settings")]
    [Range(0f, 1f)]
    public float healthChance = 0.25f;

    // ─────────────────────────────
    // INFINITE SCROLL
    // ─────────────────────────────
    [Header("Infinite Scroll")]
    public Camera mainCamera;
    public float spawnAheadDistance = 6f;
    public float despawnBelowDistance = 4f;
    public bool infiniteScroll = true;

    // ─────────────────────────────
    // PRIVATE VARIABLES
    // ─────────────────────────────
    private float currentY = 0f;
    private float lastX = 0f;
    private int lastDirection = 1;
    private List<GameObject> spawnedPlatforms = new List<GameObject>();
    private float camHalfHeight;

    void Start()
    {
        if (platformPrefab == null)
        {
            Debug.LogError("Platform Prefab not assigned!");
            return;
        }

        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera != null) camHalfHeight = mainCamera.orthographicSize;

        InitializePlatforms();
    }

    void Update()
    {
        if (!infiniteScroll || mainCamera == null) return;

        float camTop = mainCamera.transform.position.y + camHalfHeight;
        float camBottom = mainCamera.transform.position.y - camHalfHeight;

        while (currentY < camTop + spawnAheadDistance)
            SpawnNextPlatform();

        DespawnOldPlatforms(camBottom - despawnBelowDistance);
    }

    // ⭐ RESET FUNCTION FOR CHECKPOINT RESPAWNS
    public void ResetSpawner(Vector3 respawnPosition)
    {
        foreach (GameObject platform in spawnedPlatforms)
        {
            if (platform != null)
                Destroy(platform);
        }

        spawnedPlatforms.Clear();

        currentY = respawnPosition.y;
        lastX = respawnPosition.x;
        lastDirection = 1;

        InitializePlatformsFromCheckpoint(respawnPosition);
    }

    private void InitializePlatforms()
    {
        // First base platform at ground level
        SpawnPlatformAt(0f, 0f, false, false);

        for (int i = 1; i < platformCount; i++)
            SpawnNextPlatform();
    }

    private void InitializePlatformsFromCheckpoint(Vector3 checkpointPos)
    {
        // Platform directly under the checkpoint position
        SpawnPlatformAt(checkpointPos.x, checkpointPos.y - 0.5f, false, false);

        for (int i = 1; i < platformCount; i++)
            SpawnNextPlatform();
    }

    void SpawnNextPlatform()
    {
        int newDirection = (Random.value < zigzagBias) ? -lastDirection : lastDirection;
        float offsetX = newDirection * Random.Range(minXMove, maxXMove);
        float newX = Mathf.Clamp(lastX + offsetX, minX, maxX);

        if (Mathf.Abs(newX - lastX) < minXMove * 0.5f)
        {
            newDirection = -newDirection;
            newX = Mathf.Clamp(lastX + newDirection * Random.Range(minXMove, maxXMove), minX, maxX);
        }

        float gap = fixedYGap + Random.Range(-gapVariation, gapVariation);
        currentY += Mathf.Max(1f, gap);

        bool spawnCoin = coinPrefab != null && Random.value < coinChance;
        bool isMoving = movingPlatformPrefab != null && Random.value < movingPlatformChance;

        SpawnPlatformAt(newX, currentY, spawnCoin, isMoving);

        lastX = newX;
        lastDirection = newDirection;
    }

    void SpawnPlatformAt(float x, float y, bool spawnCoin, bool isMoving)
    {
        Vector3 pos = new Vector3(x, y, 0f);

        GameObject prefabToUse = isMoving ? movingPlatformPrefab : platformPrefab;
        GameObject platform = Instantiate(prefabToUse, pos, Quaternion.identity);
        platform.transform.SetParent(transform);

        spawnedPlatforms.Add(platform);

        // Spawn Coin
        if (spawnCoin)
        {
            Vector3 coinPos = pos + new Vector3(0f, coinHeightOffset, 0f);
            GameObject coin = Instantiate(coinPrefab, coinPos, Quaternion.identity);
            coin.transform.SetParent(platform.transform);
        }

        // Spawn Health Pickup
        if (healthPickupPrefab != null && Random.value < healthChance)
        {
            Vector3 healthPos = pos + new Vector3(0f, 1.5f, 0f);

            GameObject health = Instantiate(
                healthPickupPrefab,
                healthPos,
                Quaternion.identity
            );

            health.transform.SetParent(platform.transform);
        }
    }

    void DespawnOldPlatforms(float belowY)
    {
        for (int i = spawnedPlatforms.Count - 1; i >= 0; i--)
        {
            if (spawnedPlatforms[i] == null)
            {
                spawnedPlatforms.RemoveAt(i);
                continue;
            }

            if (spawnedPlatforms[i].transform.position.y < belowY)
            {
                Destroy(spawnedPlatforms[i]);
                spawnedPlatforms.RemoveAt(i);
            }
        }
    }

    public float GetTopY() => currentY;

    public void SpawnMorePlatforms(int count)
    {
        for (int i = 0; i < count; i++) SpawnNextPlatform();
    }
}