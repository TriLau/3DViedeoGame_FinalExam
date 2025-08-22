using UnityEngine;
using System.Collections;

public class ItemSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject medicalBoxPrefab;
    [SerializeField] private GameObject ammoBoxPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private Transform player;    
    [SerializeField] private float spawnRadius = 10f; 
    [SerializeField] private float minSpawnTime = 30f;
    [SerializeField] private float maxSpawnTime = 60f;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);

            SpawnItem();
        }
    }

    private void SpawnItem()
    {
        if (player == null) return;

        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPos = player.position + new Vector3(randomCircle.x, 0, randomCircle.y);

        GameObject prefabToSpawn = Random.value > 0.5f ? medicalBoxPrefab : ammoBoxPrefab;

        Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
    }
}
