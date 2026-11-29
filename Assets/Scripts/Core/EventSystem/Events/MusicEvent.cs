using System;
using UnityEngine;

[Serializable]
public struct MusicEventOptions
{
    public MusicEvent data;
}

[CreateAssetMenu(fileName = "New Music Event", menuName = "ScriptableObjects/Events/Music Event")]
public class MusicEvent : ParamEvent<MusicEventOptions> { }