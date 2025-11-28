using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    public float speed = 5f;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal"); // WASD + Arrow Keys
        float v = Input.GetAxisRaw("Vertical");

        rb.linearVelocity = new Vector2(h * speed, v * speed);

        Debug.Log("Input: " + h + ", " + v);
    }
}
