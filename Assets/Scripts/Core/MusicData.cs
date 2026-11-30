using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "New Music Data", menuName = "ScriptableObjects/Data/Music Data")]
public class MusicData : ScriptableObject
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private AudioMixerGroup group;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;
    [SerializeField] private float defaultCrossfadeDuration = 0.5f;
    [SerializeField] private bool loop = false;

    public AudioClip Clip { get => clip; }
    public AudioMixerGroup Group { get => group; }
    public float Volume { get => volume; }
    public bool Loop { get => loop; }
    public float CrossfadeDuration { get => defaultCrossfadeDuration; }
}