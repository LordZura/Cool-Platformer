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

    public AudioSource Audio;
    private AudioSource WalkingAudio;

    public AudioClip Walking;
    public AudioClip Jump;
    public AudioClip ExtraJump;
    public AudioClip Checkpoint;
    public AudioClip Death;
    public AudioClip ExplodeSound;


    private bool IsDead = false;
    private bool IsExploded = false;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        WalkingAudio = gameObject.AddComponent<AudioSource>();
        WalkingAudio.clip = Walking;
        WalkingAudio.loop = true;
        WalkingAudio.playOnAwake = false;
        WalkingAudio.volume = Audio.volume;
        WalkingAudio.outputAudioMixerGroup = Audio.outputAudioMixerGroup;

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
                Audio.PlayOneShot(Jump);
            }
            else if (ExtraJumps > 0){
                ExtraJumps -= 1;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                Audio.PlayOneShot(ExtraJump);
            }
        }

        if (CanMove && MoveDirection != 0 && IsGrounded)
        {
            if (!WalkingAudio.isPlaying)
            {
                WalkingAudio.Play();
            }
        }
        else if (WalkingAudio.isPlaying)
        {
            WalkingAudio.Stop();
        }

        SetAnimation(MoveDirection);

        if (transform.position.y < FallOffPoint){
            Die();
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
        Audio.PlayOneShot(Death);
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
        if (IsDead) return;
        CanMove = false;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        StartCoroutine(TimerDie());
        IsDead = true;
    }

    public void Explode(){
        if (IsExploded) return;
        ParticleEffect.SetActive(true);
        Audio.PlayOneShot(ExplodeSound);
        IsExploded = true;
    }


    public void Message(DeathEventArea area){
        DeathArea = area;
    }
}