using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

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

    void Update(){
        if (health <= 0){
            Die();
        }
    }

    private void OnCollisionEnter2D(Collision2D other){
        if (other.gameObject.tag == "Damage"){
            DamagePlayer();
        }
    }

    private void DamagePlayer(){
        health -= 25;

        playerMovement.Knockback();

        StartCoroutine(Blink());
    }

    private IEnumerator Blink(){

        sprite.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sprite.color = Color.white;
    }

    public void Die(){
        SceneManager.LoadScene("Game");
    }
}