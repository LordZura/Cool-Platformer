using Unity.VisualScripting;
using UnityEngine;

public class Damage : MonoBehaviour
{

    public SpriteRenderer sprite;
    public float maxHealth = 100;
    public float health;
    public PlayerMovement playerMovement;

    void Start(){
        sprite = GetComponent<SpriteRenderer>();
        health = maxHealth;
    }

    private void OnCollisionEnter2D(Collision2D other){
        if (other.gameObject.tag == "Damage"){
            DamagePlayer();
        }
    }

    private void DamagePlayer(){
        health -= 25;

        playerMovement.Knockback();
    }
}