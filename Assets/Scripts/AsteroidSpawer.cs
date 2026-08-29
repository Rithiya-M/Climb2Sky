using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public float spawnInterval = 1.5f; // Time between each asteroid drop
    public float spawnHeightAboveCam = 3.0f;

    // Adjust to match your left/right screen boundaries
    public float minX = -3.5f;
    public float maxX = 3.5f;

    private Camera mainCam;
    private float timer;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnRandomAsteroid();
            timer = 0f;
        }
    }

    void SpawnRandomAsteroid()
    {
        if (asteroidPrefab == null || mainCam == null) return;

        // Calculate Y position above top of camera view
        float cameraTopY = mainCam.transform.position.y + mainCam.orthographicSize;
        float spawnY = cameraTopY + spawnHeightAboveCam;

        // Pick completely random horizontal position across the screen width
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

        Instantiate(asteroidPrefab, spawnPosition, Quaternion.identity);
    }
}