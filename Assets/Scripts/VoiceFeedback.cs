using UnityEngine;
using System.Collections.Generic;

public class VoiceFeedback : MonoBehaviour
{
    public AudioSource audioSource;
    public List<AudioClip> clips; // populate in editor
    private Dictionary<string, AudioClip> map = new Dictionary<string, AudioClip>();

    void Start()
    {
        // Map keys to clips by name
        foreach (var c in clips)
        {
            if (c != null && !map.ContainsKey(c.name)) map[c.name] = c;
        }
    }

    public void PlayPhrase(string key)
    {
        if (map.ContainsKey(key))
        {
            audioSource.PlayOneShot(map[key]);
        }
        else
        {
            Debug.LogWarning("Missing voice clip: " + key);
        }
    }

    // Convenience phrases
    public void PraiseSafeCrossing() => PlayPhrase("GreatJobCrossingSafely");
    public void WarnStopAtRed() => PlayPhrase("StopAtRedLight");
}
