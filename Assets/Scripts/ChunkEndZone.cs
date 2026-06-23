using UnityEngine;

public class ChunkEndZone : MonoBehaviour
{
    GenerateWorld _generateWorld;
    
    void Start()
    {
        _generateWorld = FindFirstObjectByType<GenerateWorld>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _generateWorld.ChunkCompleted();
            Destroy(GetComponent<BoxCollider2D>());
        }
    }
}
