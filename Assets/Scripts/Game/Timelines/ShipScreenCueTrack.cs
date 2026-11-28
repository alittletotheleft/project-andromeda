using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.Playables;

[TrackColor(0.2f, 0.7f, 1f)]
[TrackClipType(typeof(ShipScreenCueClip))]
public class ShipScreenCueTrack : TrackAsset
{
    [SerializeField] private ShipScreenSlot defaultSlot;

    protected override void OnCreateClip(TimelineClip clip)
    {
        base.OnCreateClip(clip);
        if (clip.asset is ShipScreenCueClip cueClip && defaultSlot != null)
        {
            cueClip.template.shipScreenSlot = defaultSlot;
        }
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        foreach (TimelineClip clip in GetClips())
        {
            if (clip.asset is ShipScreenCueClip cueClip && cueClip.template.shipScreenSlot == null)
            {
                cueClip.template.shipScreenSlot = defaultSlot;
            }
        }
        return base.CreateTrackMixer(graph, go, inputCount);
    }
}