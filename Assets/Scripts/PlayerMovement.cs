using System.Collections;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.SceneManagement;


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

    // animation
 
    public Animator animator;

    // extra jumps

    public int ExtraJumpsValue = 2;
    private int ExtraJumps;


    public float FallOffPoint = -3f;

    private bool CanMove = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        ExtraJumps = ExtraJumpsValue;
    }

    // Update is called once per frame
    void Update()
    {
        float MoveDirection = Input.GetAxis("Horizontal");

        if (CanMove){
            rb.linearVelocity = new Vector2(MoveDirection * moveSpeed, rb.linearVelocity.y);
        }

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded){

            if (ExtraJumps >= 1){
                ExtraJumps -= 1;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
        }

        SetAnimation(MoveDirection);

        if (transform.position.y < FallOffPoint){
            CanMove = false;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            StartCoroutine(TimerDie());
        }
    }

    private void FixedUpdate(){
        if (Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer)){
            IsGrounded = true;
            ExtraJumps = ExtraJumpsValue;
        }
    }

    private void SetAnimation(float input){
        if (IsGrounded){
            if(input == 0){
                animator.Play("Idle");
            }
            else{
                animator.Play("Walking");
            }
            
        }
        else{
            if (rb.linearVelocityY > 0){
                animator.Play("Jump");
            }
            else{
                animator.Play("Falling");
            }
        }
    }

    private IEnumerator TimerDie(){
        yield return new WaitForSeconds(2f);
        Die();
    }

    public void OnCollisionEnter2D(Collision2D other){
        if (other.gameObject.tag == "Damage"){
            Die();
        }
    }

    public void Die(){
        SceneManager.LoadScene("Game");
    }
}
