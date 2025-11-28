using UnityEngine;

public class Movements : MonoBehaviour
{
    [Tooltip("Movement speed in units/second")]
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverCanvas;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement.sqrMagnitude > 1f)
            movement = movement.normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Isi kode disini
        // deklarasiin kek sensor, sifatnya tembus

        //method ini tujuannya buat deteksi tabrakan untuk
        //1. P\Tabrakan player dengan enemy
        //2. Tabrakan player dengan bullet enemy
        if (other.CompareTag("Enemy") || other.CompareTag("EnemyBullet"))
        {
            //Kondisi kalah
            //nge-freze time (semua jadi diem)
            Time.timeScale = 0;

            if(gameOverCanvas != null)
            {
                //mengaktifkan onject
                gameOverCanvas.SetActive(true);
            }
        }
    }
}
