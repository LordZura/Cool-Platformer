using UnityEngine;

public class Spikes : MonoBehaviour
{
    public GameObject[] traps;

    void Start()
    {
        // Hide all the traps at the start of the game
        foreach (GameObject trap in traps)
        {
            if (trap != null)
            {
                trap.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Activates the traps when anything enters the trigger area
        foreach (GameObject trap in traps)
        {
            if (trap != null)
            {
                trap.SetActive(true);
            }
        }
    }
}