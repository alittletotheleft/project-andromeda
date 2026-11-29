using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "New Sound Effect Data", menuName = "ScriptableObjects/Data/Sound Effect Data")]
public class SoundEffectData : ScriptableObject
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField] private AudioMixerGroup group;

    [Header("Clip Properties")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;
    [Range(0f, 0.25f)]
    [SerializeField] private float volumeVariance = 0f;
    [Range(0.5f, 1.5f)]
    [SerializeField] private float pitch = 1f;
    [Range(0f, 0.25f)]
    [SerializeField] private float pitchVariance = 0f;
    [SerializeField] private bool loop = false;

    // ive never done 3d games this is news to me
    [Header("Spatial Properties")]
    [Range(0f, 1f)]
    [SerializeField] private float spatialBlend = 1f;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 25f;

    public AudioClip Clip { get => GetRandomClip(); }
    public AudioClip[] Clips { get => clips; }
    public AudioMixerGroup Group { get => group; }
    public float Volume { get => volume + Random.Range(-volumeVariance, volumeVariance); }
    public float Pitch { get => pitch + Random.Range(-pitchVariance, pitchVariance); }
    public bool Loop { get => loop; }
    public float SpatialBlend { get => spatialBlend; }
    public float SpatialMinDistance { get => minDistance; }
    public float SpatialMaxDistance { get => maxDistance; }

    private AudioClip GetRandomClip()
    {
        if (clips.Length == 0 || clips == null) return null;
        return clips[Random.Range(0, clips.Length)];
    }
}