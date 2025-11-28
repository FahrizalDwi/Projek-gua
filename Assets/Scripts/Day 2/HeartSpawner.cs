using UnityEngine;

public class HeartSpawner : MonoBehaviour
{
    public GameObject heartPrefab;
    public float spawnInterval = 10f; // Muncul tiap 10 detik
    public float spawnYRange = 4f;    // Batas atas bawah posisi muncul
    
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnHeart();
            timer = 0;
        }
    }

    void SpawnHeart()
    {
        if (heartPrefab != null)
        {
            // Posisi random Y di sebelah kanan layar (X = 10)
            float randomY = Random.Range(-spawnYRange, spawnYRange);
            Vector3 spawnPos = new Vector3(10, randomY, 0);

            Instantiate(heartPrefab, spawnPos, Quaternion.identity);
        }
    }
}