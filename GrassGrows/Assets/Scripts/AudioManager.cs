using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource sfxSource;

    // Tracks the last time each specific clip was played
    private Dictionary<AudioClip, float> lastPlayTimes = new Dictionary<AudioClip, float>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlaySound(AudioClip clip, float volume = 1f, float minInterval = 0.05f)
    {
        if (clip == null || sfxSource == null) return;

        if (lastPlayTimes.TryGetValue(clip, out float lastTime))
        {
            if (Time.unscaledTime - lastTime < minInterval)
                return; 
        }

        lastPlayTimes[clip] = Time.unscaledTime;
        sfxSource.PlayOneShot(clip, volume);
    }
}
