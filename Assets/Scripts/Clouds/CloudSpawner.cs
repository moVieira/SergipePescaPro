using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    public GameObject[] cloudPrefabs;

    public float minY = 3f;
    public float maxY = 5f;

    public float spawnTime = 4f;

    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            SpawnCloudAtRandomX();
        }

        InvokeRepeating(nameof(SpawnCloud), spawnTime, spawnTime);
    }

    void SpawnCloudAtRandomX()
    {
        int randomIndex = Random.Range(0, cloudPrefabs.Length);
        GameObject chosenCloud = cloudPrefabs[randomIndex];

        float randomY = Random.Range(minY, maxY);
        float randomX = Random.Range(-10f, 10f);

        Vector3 pos = new Vector3(randomX, randomY, 0f);

        GameObject cloud = Instantiate(chosenCloud, pos, Quaternion.identity);

        float randomScale = Random.Range(0.8f, 1.4f);
        cloud.transform.localScale = new Vector3(randomScale, randomScale, 1f);
    }

    void SpawnCloud()
    {
        int randomIndex = Random.Range(0, cloudPrefabs.Length);

        GameObject chosenCloud = cloudPrefabs[randomIndex];

        float randomY = Random.Range(minY, maxY);

        Vector3 pos = new Vector3(12f, randomY, 0f);

        GameObject cloud =
            Instantiate(chosenCloud, pos, Quaternion.identity);

        float randomScale = Random.Range(0.8f, 1.4f);

        cloud.transform.localScale =
            new Vector3(randomScale, randomScale, 1f);
    }
}