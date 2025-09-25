using UnityEngine;

public class SoulSpawner : MonoBehaviour
{
    public GameObject soulPrefab;
    public float spawnInterval = 2f;
    public float minY = -3f;
    public float maxY = 3f;
    public float spawnX = 10f; // right side of screen

    void Start()
    {
        InvokeRepeating("SpawnSoul", 1f, spawnInterval);
    }

    void SpawnSoul()
    {
        float yPos = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(spawnX, yPos, 0);
        Instantiate(soulPrefab, spawnPos, Quaternion.identity);
    }
}
