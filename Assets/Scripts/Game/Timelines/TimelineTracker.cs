using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

[CreateAssetMenu(fileName = "Timeline Tracker", menuName = "ScriptableObjects/Data/Timeline Tracker")]
public class TimelineTracker : ScriptableObject
{
    [NonSerialized] private readonly HashSet<PlayableAsset> viewedTimelines = new();

    private void OnEnable() => viewedTimelines.Clear();

    public bool HasViewed(PlayableAsset timeline) => timeline != null && viewedTimelines.Contains(timeline);

    public void MarkViewed(PlayableAsset timeline)
    {
        if (timeline != null)
            viewedTimelines.Add(timeline);
    }

    public void ResetSession() => viewedTimelines.Clear();
}