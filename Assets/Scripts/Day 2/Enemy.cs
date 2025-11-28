using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 3f;

    [Header("Shooting")]
    public float fireRate = 2f;        // tetap! tidak berubah
    private float fireCountdown = 0f;

    [Header("Bullet Speed Scaling")]
    public float bulletSpeed = 10f;        // kecepatan awal peluru
    public float bulletSpeedIncrease = 2f; // penambah tiap 5 detik
    public float maxBulletSpeed = 30f;     // batas maksimum
    private float difficultyTimer = 0f;

    public GameObject enemyBulletPrefab;
    private int facing = 1;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        float yRot = transform.eulerAngles.y;
        facing = (Mathf.Approximately(Mathf.DeltaAngle(yRot, 180f), 0f) || transform.localScale.x < 0f) ? -1 : 1;

        var sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.flipX = (facing == 1);
    }

    void Update()
    {
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

        // Shoot timer
        fireCountdown += Time.deltaTime;
        if (fireCountdown >= fireRate)
        {
            Shoot();
            fireCountdown = 0f;
        }

        // Bullet speed scaling setiap 5 detik
        difficultyTimer += Time.deltaTime;
        if (difficultyTimer >= 5f)
        {
            bulletSpeed += bulletSpeedIncrease;

            // Clamp supaya tidak terlalu cepat
            if (bulletSpeed > maxBulletSpeed)
                bulletSpeed = maxBulletSpeed;

            difficultyTimer = 0f;
        }
    }

    void Shoot()
    {
        if (enemyBulletPrefab != null)
        {
            Vector3 spawnPosition = transform.position;
            spawnPosition.y -= 0.3f;

            GameObject bullet = Instantiate(enemyBulletPrefab, spawnPosition, Quaternion.identity);

            Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
            if (rbBullet != null)
            {
                rbBullet.linearVelocity = Vector3.left * bulletSpeed;
            }

            bullet.transform.rotation = Quaternion.Euler(0, 0, -90);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}