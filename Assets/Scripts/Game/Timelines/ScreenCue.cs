// using System;
// using UnityEngine;
// using UnityEngine.Playables;
// using UnityEngine.Timeline;

// // 1. Data on each Timeline clip
// [Serializable]
// public class ScreenCueBehaviour : PlayableBehaviour
// {
//     // public ScreenContentData contentToLoad; // Your SO or sprite/video payload
//     // public ScreenCueEvent onLoadScreenEvent;
//     [SerializeField] private VoidEvent _Test;
//     private bool hasTriggered;

//     public override void ProcessFrame(Playable playable, FrameData info, object playerData)
//     {
//         if (!hasTriggered && info.weight > 0f)
//         {
//             hasTriggered = true;
//             _Test?.Invoke();
//         }
//     }

//     public override void OnBehaviourPause(Playable playable, FrameData info)
//     {
//         hasTriggered = false; // Resets so scrubbing in Editor works repeatedly
//     }
// }

// // 2. Clip asset
// [Serializable]
// public class ScreenCueClip : PlayableAsset, ITimelineClipAsset
// {
//     public ScreenCueBehaviour template = new();
//     public ClipCaps clipCaps => ClipCaps.None;

//     public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
//     {
//         return ScriptPlayable<ScreenCueBehaviour>.Create(graph, template);
//     }
// }

// // 3. Track asset (appears in Timeline '+' menu)
// [TrackColor(0.2f, 0.7f, 1f)]
// [TrackClipType(typeof(ScreenCueClip))]
// public class ScreenCueTrack : TrackAsset { }