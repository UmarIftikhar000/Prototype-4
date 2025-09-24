using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefabs;
    private float spawnRange = 9.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(enemyPrefabs, GenerateSpawnPosition(), enemyPrefabs.transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    private Vector3 GenerateSpawnPosition() 
    {
         float spawnPosX = Random.Range(-spawnRange, spawnRange);
         float spanwPosZ = Random.Range(-spawnRange, spawnRange);
         Vector3 randomPos = new Vector3(spawnPosX, 0, spanwPosZ);
         Instantiate(enemyPrefabs, randomPos, transform.rotation);
         return randomPos;

    }
}
