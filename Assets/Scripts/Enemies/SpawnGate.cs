using System.Collections;
using UnityEngine;

public class SpawnGate : MonoBehaviour
{
    [SerializeField] Transform spawnPoint;
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] float spawnInterval = 5f;
    [SerializeField] int maxSpawnedRobots = 5;

    int currentSpawnedRobots = 0;

    void Start()
    {
        StartCoroutine(SpawnEnemiesJob());
    }

    
    void Update()
    {
        
    }

    IEnumerator SpawnEnemiesJob()
    {
        while(currentSpawnedRobots < maxSpawnedRobots) {
            yield return new WaitForSeconds(spawnInterval);
            Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
            currentSpawnedRobots++;
        }
    }

    public int GetMaxSpawnedRobots()
    {
        return maxSpawnedRobots;
    }
}
