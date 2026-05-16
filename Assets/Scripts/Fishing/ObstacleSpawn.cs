using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;

    public float minY = -5f;
    public float maxY = -1f;

    public float spawnTime = 3f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnObstacle), 1f, spawnTime);
    }

    void SpawnObstacle()
    {
        int randomIndex =
            Random.Range(0, obstaclePrefabs.Length);

        GameObject chosenObstacle =
            obstaclePrefabs[randomIndex];

        float randomY =
            Random.Range(minY, maxY);

        Vector3 pos =
            new Vector3(10f, randomY, 0f);

        Instantiate(chosenObstacle, pos, Quaternion.identity);
    }
}