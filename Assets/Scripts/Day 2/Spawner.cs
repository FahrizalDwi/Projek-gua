using UnityEngine;

public class Spawner : MonoBehaviour
{
    //Tulis kode disini
    public GameObject EnemyPrefab;
    public float SpawnInterval = 3f; // jadi tiap 3 detim enemy di spawn
    private float SinceLastSpawn = 0; // sebagai counter untuk spawner
    public float spawnBoundaryY = 5f;
    public float spawnBoundaryX = 10f;

    void Update()
    {
        SinceLastSpawn += Time.deltaTime;
        if (SinceLastSpawn >= SpawnInterval)
        {
            SpawnEnemy();
            SinceLastSpawn = 0;
        }
    }

    // method untuk spawn enemy
    void SpawnEnemy()
    {
        if(EnemyPrefab == null)
        {
            Debug.Log("Prefab Enemy gak ada, tambahkan dulu lek");
            return;
        }
        
        // buat posisi y secara random
        float RandomY = Random.Range(-spawnBoundaryY, spawnBoundaryY);
        //Vector3 yang akan digunakan untuk posisi dari enemy
        Vector3 spawnPosition = new Vector3(spawnBoundaryX, RandomY, 0);

        //Melakukan spawning enemy dengan method Instantiate()
        //instantiate memiliki 
        //Quaternion untuk menganukan rotasi
        GameObject enemy = Instantiate(EnemyPrefab, spawnPosition, Quaternion.identity);
    }
}