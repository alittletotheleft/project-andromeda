using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "New Music Data", menuName = "ScriptableObjects/Data/Music Data")]
public class MusicData : ScriptableObject
{
    public AudioClip clip;
    public AudioMixerGroup group;
    [Range(0f, 1f)] public float volume = 1f;
    public bool loop = false;
}