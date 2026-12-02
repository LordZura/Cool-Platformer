using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public float jumpForce = 5f;
    public float moveSpeed = 5f;
    private Rigidbody2D rb;

    // ground checks

    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;

    private bool IsGrounded;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float MoveDirection = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(MoveDirection * moveSpeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded){
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate(){
        IsGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
}
