using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GenerateWorld : MonoBehaviour
{
    [SerializeField] private GameObject[] _prefabs;
    
    private List<GameObject> _loadedChunks = new List<GameObject>();
    private Vector2 _spawnPos = new Vector2(0,2);
    
    private void Start()
    {
        //create the first three chunks
        for (int i = 0; i < 3; i++) {SpawnChunk();}
    }
    
    private void SpawnChunk()
    {
        int prefabIndex = Random.Range(0, _prefabs.Length);
        GameObject prefab = _prefabs[prefabIndex];
        GameObject chunk = Instantiate(prefab, _spawnPos, Quaternion.identity);
        _loadedChunks.Add(chunk);
        _spawnPos.y += 4f;
    }

    private void DeleteChunk()
    {
        Destroy(_loadedChunks[0]);
        _loadedChunks.RemoveAt(0);
    }
    
    public void ChunkCompleted()
    {
        if (FindFirstObjectByType<PlayerMovement>().GetPlayerYPosition() > 6)
        {
            SpawnChunk();
            DeleteChunk();
        }
    }
}