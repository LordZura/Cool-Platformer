using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathEventArea : MonoBehaviour
{
    public bool DeathMessage = true;
    [TextArea] public string MessageString;

    [Tooltip("Said on later runs, one more each time this area's message comes up again. After the last one the area goes quiet.")]
    [TextArea] public string[] FollowUps;
    [Tooltip("When the lines run out, keep saying the last one instead of going quiet.")]
    public bool RepeatLast;

    [Header("Victory")]
    public bool AmIFinal = false;
    public int AmountOfCallToWin = 17;

    private bool usedThisRun;

    // How many times each area has spoken. Kept across restarts (scene reloads),
    // wiped when the game is quit and opened again.
    private static readonly Dictionary<string, int> timesSaid = new Dictionary<string, int>();

    // Shared victory counter across all DeathEventArea objects.
    private static int CalledCount = 0;
    private static bool HasWon = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnLaunch()
    {
        timesSaid.Clear();
        CalledCount = 0;
        HasWon = false;
    }

    private string SaveKey => "MessageStage_" + SceneManager.GetActiveScene().name + "_" + name;

    public void OnTriggerEnter2D(Collider2D other){
        PlayerMovement playerMovement = other.GetComponentInParent<PlayerMovement>();
        if (playerMovement == null) return;

        if (DeathMessage){
            // Said when the player dies, not now.
            playerMovement.Message(this);
        }
        else {
            string line = TakeLine();
            if (line != null){
                TextWritter textWritter = FindAnyObjectByType<TextWritter>();
                textWritter.SendText(line);
            }
        }
    }

    // This run's line for this area, moving it one step along for next time.
    // Null when the area has nothing to say (already used this run, or it went quiet).
    public string TakeLine(){
        if (usedThisRun) return null;
        usedThisRun = true;

        string[] followUps = FollowUps ?? new string[0];

        timesSaid.TryGetValue(SaveKey, out int stage);
        timesSaid[SaveKey] = stage + 1;

        int count = followUps.Length + 1;
        if (stage >= count){
            if (!RepeatLast) return null;
            stage = count - 1;
        }

        string line = stage == 0 ? MessageString : followUps[stage - 1];

        if (AmIFinal && !HasWon){
            CalledCount++;

            if (CalledCount >= AmountOfCallToWin){
                Win();
            }
        }

        return line;
    }

    private void Win(){
        if (HasWon) return;

        HasWon = true;

        FinishGame finishGame = FindAnyObjectByType<FinishGame>();
        if (finishGame != null){
            finishGame.Won();
        }
    }
}