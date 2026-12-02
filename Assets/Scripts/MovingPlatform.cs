using Unity.VisualScripting;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float moveSpeed = 2f;
    public Transform[] points;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int i;

    void Start()
    {
        transform.position = points[0].position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, points[i].position) < 0.01f){
            i++;
            if(i == points.Length){
                i = 0;
            }
        }

        transform.position = Vector2.MoveTowards(transform.position, points[i].position, moveSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D other){
        if (other.gameObject.tag == "Player"){
            other.transform.SetParent(transform);
        }
    }
    private void OnCollisionExit2D(Collision2D other){
        if (other.gameObject.tag == "Player"){
            other.transform.SetParent(null);
        }
    }
}
