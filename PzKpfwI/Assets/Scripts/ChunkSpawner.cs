using UnityEngine;

public class ChunkSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _chunkPrefab;

    [SerializeField] private int _startChunkCount;
    [SerializeField] float _chunkLength;

    private void Start()
    {
        for (int i = 0; i < _startChunkCount; i++)
        {
            SpawnChunk(new Vector3(0, 0, _chunkLength * i));            
        }
    }

    public void StepOnChunk(Chunk currentChunk)
    {
        SpawnChunk(currentChunk.transform.position + (Vector3.forward * _startChunkCount * _chunkLength));
    }

    public void SpawnChunk(Vector3 spawnPosition)
    {
        Chunk newChunk = Instantiate(_chunkPrefab, spawnPosition, Quaternion.identity, transform).GetComponent<Chunk>();

        newChunk.chunkSpawner = this;
    }
}
