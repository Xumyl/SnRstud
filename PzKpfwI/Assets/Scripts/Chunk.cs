using System.Collections;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    public ChunkSpawner chunkSpawner;

    [SerializeField] private Transform[] _pointsToSpawn;
    [SerializeField] private GameObject[] _prefabToSpawn;

    [SerializeField] private int _enemiesMinCount;
    [SerializeField] private int _enemiesMaxCount;

    [SerializeField] private float _enemySpawnTimer;


    private void Start()
    {
        Transform randomPoint = _pointsToSpawn[Random.Range(0, _pointsToSpawn.Length)];
        GameObject randomPrefab = _prefabToSpawn[Random.Range(0, _prefabToSpawn.Length)];

        if (randomPrefab.gameObject.CompareTag("Enemy"))
        {
            StartCoroutine(EnemySpawnCoroutine(randomPrefab, randomPoint));
        }
        else
        {
            Instantiate(randomPrefab, randomPoint.position, randomPoint.rotation, transform);
        }

        
    }

    IEnumerator EnemySpawnCoroutine(GameObject randomPrefab, Transform randomPoint)
    {
        int randomCount = Random.Range(_enemiesMinCount, _enemiesMaxCount);

        for (int i = 0; i < randomCount; i++)
        {
            Instantiate(randomPrefab, randomPoint.position, randomPoint.rotation, transform);
            yield return new WaitForSeconds(_enemySpawnTimer);
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            chunkSpawner.StepOnChunk(this);
        }
    }
}
