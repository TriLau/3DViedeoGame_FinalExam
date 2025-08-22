using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform player;         
    public float spawnRadius = 10f;  
    public int spawnCount = 5;       
    public float spawnInterval = 5f; 

    private float timer;

    void Update()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnZombies();
            timer = 0f;
        }
    }

    void SpawnZombies()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 randomPos = Random.insideUnitCircle.normalized * spawnRadius;
            Vector3 spawnPos = player.position + new Vector3(randomPos.x, 0, randomPos.y);

            Instantiate(zombiePrefab, spawnPos, Quaternion.identity);
        }
    }
}
