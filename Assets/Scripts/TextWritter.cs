using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;

// Types messages out letter by letter.
// Tags you can put inside any message:
//   [pause]        wait DefaultPause seconds
//   [pause=1.2]    wait 1.2 seconds
//   [speed=0.1]    from here on, 0.1 seconds per letter (bigger = slower)
//   [speed]        back to normal speed
// Commas and . ! ? also pause a little on their own.
public class TextWritter : MonoBehaviour
{
    public TMP_Text TargetText;

    [Header("Typing")]
    public float CharDelay = 0.04f;
    public float CommaPause = 0.12f;
    public float SentencePause = 0.3f;
    public float DefaultPause = 0.5f;

    [Header("Typing sound")]
    public AudioClip TypingSound;
    public AudioSource SoundSource;
    [Range(0f, 1f)] public float SoundVolume = 0.6f;
    [Tooltip("Play the sound every N letters (spaces don't count).")]
    public int SoundEveryChars = 2;
    public float PitchMin = 0.9f;
    public float PitchMax = 1.1f;

    private Coroutine typing;

    // Survives level restarts, resets when the game is quit and opened again.
    private static bool welcomed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnLaunch() { welcomed = false; }

    void Start()
    {
        if (!welcomed){
            welcomed = true;
            SendText("Welcome to my game! Hope you wont Rage Quit >:)");
        }
        else {
            TargetText.text = "";
        }
    }

    public void SendText(string Text){
        if (typing != null) StopCoroutine(typing);
        typing = StartCoroutine(Type(Text ?? ""));
    }

    private IEnumerator Type(string raw){
        // Strip [pause]/[speed] tags out, remembering where they were (counted in visible letters).
        StringBuilder clean = new StringBuilder();
        List<char> visible = new List<char>();
        List<float> pauseBefore = new List<float> { 0f };
        List<float> speedFrom = new List<float> { -1f };

        int i = 0;
        while (i < raw.Length){
            char c = raw[i];

            if (c == '['){
                int close = raw.IndexOf(']', i);
                if (close > i && TryTag(raw.Substring(i + 1, close - i - 1), out bool isPause, out float value)){
                    int at = visible.Count;
                    if (isPause) pauseBefore[at] += value;
                    else speedFrom[at] = value;
                    i = close + 1;
                    continue;
                }
            }

            // TMP rich text tags like <b> or <color=red> are not letters.
            if (c == '<' && TargetText.richText){
                int close = raw.IndexOf('>', i);
                if (close > i + 1 && (char.IsLetter(raw[i + 1]) || raw[i + 1] == '/' || raw[i + 1] == '#')){
                    clean.Append(raw, i, close - i + 1);
                    i = close + 1;
                    continue;
                }
            }

            clean.Append(c);
            visible.Add(c);
            pauseBefore.Add(0f);
            speedFrom.Add(-1f);
            i++;
        }

        TargetText.text = clean.ToString();
        TargetText.maxVisibleCharacters = 0;

        float delay = CharDelay;
        int sinceSound = 0;

        for (int n = 0; n < visible.Count; n++){
            if (speedFrom[n] >= 0f) delay = speedFrom[n] > 0f ? speedFrom[n] : CharDelay;
            if (pauseBefore[n] > 0f) yield return new WaitForSeconds(pauseBefore[n]);

            TargetText.maxVisibleCharacters = n + 1;

            char c = visible[n];
            if (!char.IsWhiteSpace(c)){
                if (sinceSound % Mathf.Max(1, SoundEveryChars) == 0) PlayTick();
                sinceSound++;
            }

            if (n == visible.Count - 1) break;

            float wait = delay;
            char next = visible[n + 1];
            bool breakAfter = char.IsWhiteSpace(next) || next == '.' || next == '!' || next == '?' || next == ',';
            if (breakAfter){
                if (c == '.' || c == '!' || c == '?') wait += SentencePause;
                else if (c == ',') wait += CommaPause;
            }
            yield return new WaitForSeconds(wait);
        }

        // Show everything, including any rich text after the last letter.
        TargetText.maxVisibleCharacters = 99999;
        typing = null;
    }

    // [pause], [pause=1.2], [speed=0.1], [speed] (speed 0 = back to normal)
    private bool TryTag(string tag, out bool isPause, out float value){
        isPause = false;
        value = 0f;
        string name = tag;
        string arg = null;
        int eq = tag.IndexOf('=');
        if (eq >= 0){
            name = tag.Substring(0, eq);
            arg = tag.Substring(eq + 1);
        }
        name = name.Trim().ToLowerInvariant();

        if (name == "pause"){
            isPause = true;
            if (arg == null) { value = DefaultPause; return true; }
            return float.TryParse(arg, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out value);
        }
        if (name == "speed"){
            if (arg == null) { value = 0f; return true; }
            return float.TryParse(arg, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out value);
        }
        return false;
    }

    private void PlayTick(){
        if (TypingSound == null) return;
        if (SoundSource == null){
            SoundSource = gameObject.AddComponent<AudioSource>();
            SoundSource.playOnAwake = false;
        }
        SoundSource.pitch = Random.Range(PitchMin, PitchMax);
        SoundSource.PlayOneShot(TypingSound, SoundVolume);
    }
}
