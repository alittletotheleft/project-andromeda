using System;
using UnityEngine;

[Serializable]
public struct TransitionEventOptions
{
    public Action callback;
}

[CreateAssetMenu(fileName = "New Transition Event", menuName = "ScriptableObjects/Events/Transition Event")]
public class TransitionEvent : ParamEvent<TransitionEventOptions> { }