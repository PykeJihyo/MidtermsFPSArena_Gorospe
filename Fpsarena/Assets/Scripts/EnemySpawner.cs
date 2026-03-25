using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRange = 30f;
    public int enemyCount = 10;

    void Start()
    {
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        int spawned = 0;
        int attempts = 0;

        while (spawned < enemyCount && attempts < 100)
        {
            if (Spawn())
            {
                spawned++;
            }

            attempts++;
        }
    }

    bool Spawn()
    {
        RaycastHit hit;

        Vector3 randomPos = new Vector3(
            Random.Range(-spawnRange, spawnRange),
            0f,
            Random.Range(-spawnRange, spawnRange)
        );

        Vector3 rayOrigin = randomPos + Vector3.up * 50f;

        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, 100f))
        {
            Instantiate(enemyPrefab, hit.point, Quaternion.identity);
            return true;
        }

        return false;
    }
}   