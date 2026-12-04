using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.SceneManagement;


public class PlayerMovement : MonoBehaviour
{

    public float jumpForce = 5f;
    public float moveSpeed = 5f;
    private Rigidbody2D rb;

    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;

    private bool IsGrounded;
 
    public Animator animator;

    public int ExtraJumpsValue = 2;
    private int ExtraJumps;

    public float FallOffPoint = -3f;

    private bool CanMove = true;

    public GameObject ParticleEffect;
    public SpriteRenderer sprite;
    public Death deathScript;

    private DeathEventArea DeathArea;
    private bool DeathTextSent;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        ExtraJumps = ExtraJumpsValue;

        if (PlayerPrefs.HasKey("CheckpointX"))
        {
            float spawnX = PlayerPrefs.GetFloat("CheckpointX");
            float spawnY = PlayerPrefs.GetFloat("CheckpointY");
            transform.position = new Vector3(spawnX, spawnY, transform.position.z);
        }
        ParticleEffect.SetActive(false);
    }

    void Update()
    {
        float MoveDirection = Input.GetAxisRaw("Horizontal");

        if (CanMove){
            rb.linearVelocity = new Vector2(MoveDirection * moveSpeed, rb.linearVelocity.y);
        }

        if (Input.GetKeyDown(KeyCode.Space) && CanMove){
            if (IsGrounded){
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                IsGrounded = false;
            }
            else if (ExtraJumps > 0){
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
        else {
            IsGrounded = false;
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
        if (!DeathTextSent){
            DeathTextSent = true;
            string line = DeathArea != null ? DeathArea.TakeLine() : null;
            TextWritter textWritter = FindAnyObjectByType<TextWritter>();
            textWritter.SendText(line ?? "");
        }
        yield return new WaitForSeconds(2f);
        StartCoroutine(deathScript.Die());
    }

    public void OnCollisionEnter2D(Collision2D other){
        if (other.gameObject.tag == "Damage"){
            CanMove = false;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            Die();
        }
    }

    public void Die(){
        StartCoroutine(TimerDie());
    }

    public void Explode(){
        ParticleEffect.SetActive(true);
    }


    public void Message(DeathEventArea area){
        DeathArea = area;
    }
}
