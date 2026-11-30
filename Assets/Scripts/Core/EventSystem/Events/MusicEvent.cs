using System;
using UnityEngine;

[Serializable]
public struct MusicEventOptions
{
    public MusicData data;
    public float crossfadeDuration;
}

[CreateAssetMenu(fileName = "New Music Event", menuName = "ScriptableObjects/Events/Music Event")]
public class MusicEvent : ParamEvent<MusicEventOptions> { }