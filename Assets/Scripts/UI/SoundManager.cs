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

    private static bool muted; //Se mantiene al cambiar de escena

    private void Awake()
    {
        //Se queda el nuevo: es el que tiene el botón y los iconos de esta escena
        if (Instance != null) Destroy(Instance.gameObject);

        Instance = this;

        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        foreach (Sound sound in sounds)
        {
            soundLookup.Add(sound.id, sound);
        }

        ApplyMute();
    }

    public void PlaySound(SoundId id)
    {
        if (!soundLookup.TryGetValue(id, out Sound sound) || sound.clip == null) return;
        audioSource.PlayOneShot(sound.clip, sound.volume);
    }

    public void Mute()
    {
        muted = !muted;
        ApplyMute();
    }

    private void ApplyMute()
    {
        audioSource.mute = muted;
        audioIconON.SetActive(!muted);
        audioIconOFF.SetActive(muted);
    }
}
