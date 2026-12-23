using System.Collections.Generic;
using UnityEngine;

public enum SoundId
{
    correct,
    incorrect,
    rewards,
    upgrade,
    play,
    floatReward
}

[System.Serializable]
public class Sound
{
    public SoundId id;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private List<Sound> sounds = new List<Sound>();

    private readonly Dictionary<SoundId, Sound> soundLookup = new Dictionary<SoundId, Sound>();
    private AudioSource audioSource;

    [SerializeField] private GameObject audioIconON;
    [SerializeField] private GameObject audioIconOFF;

    private float vol = 0;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        vol = audioSource.volume;

        foreach (Sound sound in sounds)
        {
            soundLookup.Add(sound.id, sound);
        }
    }

    public void PlaySound(SoundId id)
    {
        if (!soundLookup.TryGetValue(id, out Sound sound) || sound.clip == null) return;
        audioSource.PlayOneShot(sound.clip, sound.volume);
    }

    public void Mute()
    {
        audioIconON.SetActive(!audioIconON.activeInHierarchy);
        audioIconOFF.SetActive(!audioIconON.activeInHierarchy);
        if (audioSource.volume == 0)
        {
            audioSource.volume = vol;
            return;
        }
        audioSource.volume = 0f;
    }
}
