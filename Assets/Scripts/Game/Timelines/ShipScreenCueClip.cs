using System;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.Playables;

[Serializable]
public class ShipScreenCueClip : PlayableAsset, ITimelineClipAsset
{
    public ShipScreenCueBehavior template = new();
    public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<ShipScreenCueBehavior>.Create(graph, template);
    }
}