using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    public GameObject[] fishPrefabs;

    public float spawnRate = 2f;
    public float minY = -3f;
    public float maxY = -1f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnFish), 1f, spawnRate);
    }

    void SpawnFish()
    {
        int randomIndex =
            Random.Range(0, fishPrefabs.Length);

        GameObject chosenFish =
            fishPrefabs[randomIndex];

        Vector3 pos = new Vector3(
            transform.position.x,
            Random.Range(minY, maxY),
            0f
        );

        Instantiate(chosenFish, pos, Quaternion.identity);
    }
}