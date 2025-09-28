using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SoundEntry
{
    public string key;
    public AudioClip clip;
}

public class SoundManager : MonoBehaviour
{
    private AudioSource sfxSource;
    [SerializeField] private PlaySoundChannelSO playSoundChannelSO;
    [SerializeField] private List<SoundEntry> soundEntries;

    private Dictionary<string, AudioClip> soundDict;

    private void Awake()
    {
        sfxSource = gameObject.GetComponent<AudioSource>();
        soundDict = new Dictionary<string, AudioClip>();
        foreach (var entry in soundEntries)
        {
            if (!soundDict.ContainsKey(entry.key))
                soundDict.Add(entry.key, entry.clip);
        }
    }

    private void OnEnable()
    {
        GetComponentInParent<InitConnector>().PlaySoundChannel.OnEventRaised += PlaySound;
    }

    private void PlaySound(string key)
    {
        if (soundDict.TryGetValue(key, out var clip) && clip != null)
            sfxSource.PlayOneShot(clip);
        else
            Debug.LogWarning($"Sound key '{key}' not found in SoundManager.");
    }
}
