using UnityEngine;

public class HeartMove : MonoBehaviour
{
    public float speed = 3f; // Kecepatan gerak hati

    void Update()
    {
        // Gerak ke Kiri
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }

    // Hapus kalau sudah keluar layar (biar ga numpuk sampah memori)
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}