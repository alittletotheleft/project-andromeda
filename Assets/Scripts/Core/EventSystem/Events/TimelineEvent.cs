using System;
using UnityEngine;
using UnityEngine.Timeline;

[Serializable]
public struct TimelineCallbackEventOptions
{
    
}

[Serializable]
public struct TimelineEventOptions
{
    public TimelineAsset sequence;
    public Action<TimelineCallbackEventOptions> callback;
}

[CreateAssetMenu(fileName = "New Timeline Event", menuName = "ScriptableObjects/Events/Timeline Event")]
public class TimelineEvent : ParamEvent<TimelineEventOptions> { }