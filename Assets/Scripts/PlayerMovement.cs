using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float MoveDirection = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(MoveDirection * moveSpeed, rb.linearVelocity.y);
    }
}
