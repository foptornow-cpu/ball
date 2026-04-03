using UnityEngine;

public class RingSpawner : MonoBehaviour
{
    public GameObject ringPrefab;
    public float spawnInterval = 2.5f;
    public float spawnHeight = 6f;
    public float minX = -6f;
    public float maxX = 6f;
    
    private int ringsSpawned = 0;
    
    void Start()
    {
        // Первое кольцо через 1 секунду
        InvokeRepeating("SpawnRing", 1f, spawnInterval);
    }
    
    void SpawnRing()
    {
        // Случайная позиция по X
        float xPos = Random.Range(minX, maxX);
        Vector2 spawnPos = new Vector2(xPos, spawnHeight);
        
        GameObject newRing = Instantiate(ringPrefab, spawnPos, Quaternion.identity);
        newRing.tag = "Ring";
        
        ringsSpawned++;
        
        // Постепенно усложняем игру (кольца появляются чаще)
        if (ringsSpawned > 10)
        {
            spawnInterval = Mathf.Max(1.2f, spawnInterval - 0.05f);
            CancelInvoke("SpawnRing");
            InvokeRepeating("SpawnRing", spawnInterval, spawnInterval);
        }
    }
}