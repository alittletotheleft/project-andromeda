using System;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.Playables;

[Serializable]
public class ScreenCueClip : PlayableAsset, ITimelineClipAsset
{
    public ScreenCueBehaviour template = new();
    public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<ScreenCueBehaviour>.Create(graph, template);
    }
}