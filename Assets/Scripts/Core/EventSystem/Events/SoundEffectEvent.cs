using System;
using UnityEngine;

[Serializable]
public struct SoundEffectEventOptions
{
    public SoundEffectData data;
    public Vector3 position;
    public Transform followTarget;
}

[CreateAssetMenu(fileName = "New Sound Effect Event", menuName = "ScriptableObjects/Events/Sound Effect Event")]
public class SoundEffectEvent : ParamEvent<SoundEffectEventOptions> { }