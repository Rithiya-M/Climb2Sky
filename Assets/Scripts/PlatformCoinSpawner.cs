using UnityEngine;

public class PlatformCoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;

    [Range(0f, 100f)]
    public float spawnChance = 65f;

    public int maxCoins = 3;
    public float coinSpacing = 0.7f;
    public float heightAbovePlatform = 0.6f;

    void Start()
    {
        if (Random.Range(0f, 100f) <= spawnChance)
        {
            SpawnCoinCluster();
        }
    }

    void SpawnCoinCluster()
    {
        int coinCount = Random.Range(1, maxCoins + 1);
        float startX = -((coinCount - 1) * coinSpacing) / 2f;

        for (int i = 0; i < coinCount; i++)
        {
            float x = startX + i * coinSpacing;

            Vector3 position = transform.position +
                new Vector3(x, heightAbovePlatform, 0f);

            GameObject coin = Instantiate(
                coinPrefab,
                position,
                Quaternion.identity
            );

            coin.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
        }
    }
}