using UnityEngine;

public class FallingObjectTrap : MonoBehaviour
{
    public Rigidbody2D rb;

    void Start(){
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnCollisionEnter2D(Collision2D other){
        if (other.gameObject.tag == "Player"){
            Fall();
        }
    }

    public void Fall(){
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
}