using UnityEngine;

public class FinishGame : MonoBehaviour
{

    public GameObject GameOverScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameOverScreen.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void Won(){
        GameOverScreen.SetActive(true);

        PlayerMovement playerMovement = FindAnyObjectByType<PlayerMovement>();
        playerMovement.enabled = false;
    }


    
}
