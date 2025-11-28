using UnityEngine;

public class Movements : MonoBehaviour
{
    [Tooltip("Movement speed in units/second")]
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    [Header("Health System")]
    public int maxHealth = 3;
    private int currentHealth;
    public GameObject[] hearts;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverCanvas;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip hurtSound;
    public AudioClip gameOverSound;
    public AudioClip healSound; // <--- BARU: Suara pas dapat hati

    [Header("Background Music")]
    public AudioSource bgmSource;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI(); // Pastikan UI benar saat mulai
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
        // KENA MUSUH
        if (other.CompareTag("Enemy") || other.CompareTag("EnemyBullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
        
        // KENA HATI (ITEM) <--- BARU
        else if (other.CompareTag("HeartItem"))
        {
            Heal(1); // Nambah 1 nyawa
            Destroy(other.gameObject); // Hapus item hatinya dari layar
        }
    }

    void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        UpdateHealthUI(); // Update tampilan hati

        if (hurtSound != null && audioSource != null)
            audioSource.PlayOneShot(hurtSound);

        if (currentHealth <= 0)
            GameOver();
    }

    // FUNGSI NAMBAH NYAWA (BARU)
    void Heal(int amount)
    {
        // Cuma bisa nambah kalau nyawa belum full
        if (currentHealth < maxHealth)
        {
            currentHealth += amount;
            
            // Pastikan tidak melebihi batas (misal jadi 4)
            if (currentHealth > maxHealth) currentHealth = maxHealth;

            UpdateHealthUI(); // Nyalakan lagi gambar hatinya

            // Play sound heal (opsional)
            if (healSound != null && audioSource != null)
            {
            // Angka 2f artinya 2 kali lipat lebih keras dari volume aslinya
            // Kamu bisa ganti jadi 3f, 4f, atau 5f kalau masih kurang keras
            audioSource.PlayOneShot(healSound, 7f); 
            }
        }
    }

    // Update Gambar Hati (Biar rapi dipisah ke fungsi sendiri)
    void UpdateHealthUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
                hearts[i].SetActive(true);  // Nyala kalau nyawa masih ada
            else
                hearts[i].SetActive(false); // Mati kalau nyawa sudah hilang
        }
    }

    void GameOver()
    {
        if (bgmSource != null) bgmSource.Stop();
        if (gameOverSound != null && audioSource != null) audioSource.PlayOneShot(gameOverSound);
        if (gameOverCanvas != null) gameOverCanvas.SetActive(true);
        Time.timeScale = 0f;
    }
}