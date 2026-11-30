using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[RequireComponent(typeof(PlayableDirector))]
public class Director : MonoBehaviour
{
    [SerializeField] private PlayableDirector director;
    [SerializeField] private TimelineTracker tracker;
    private Action<TimelineCallbackEventOptions> currentCallback;
    private bool isQuitting;

    private void Awake()
    {
        currentCallback = null;
        isQuitting = false;
    }

    private void OnEnable()
    {
        director.stopped += OnDirectorStopped;
    }

    private void OnDisable()
    {
        director.stopped -= OnDirectorStopped;
        tracker.ResetSession();
    }

    public void OnTimelinePlay(TimelineEventOptions options)
    {
        if (tracker.HasViewed(options.sequence))
        {
            options.callback.Invoke(new TimelineCallbackEventOptions { });
            return;
        }
        
        currentCallback = options.callback;
        director.playableAsset = options.sequence;
        director.time = 0f;
        director.Play();
        tracker.MarkViewed(options.sequence);
    }

    public void OnTimelineStop(TimelineEventOptions options)
    {
        director.Stop();
    }

    public void OnDirectorStopped(PlayableDirector stoppedDirector)
    {
        // Frankly some stupid shit
        // if (!Application.isPlaying || this == null || !isActiveAndEnabled)
        //     return;
        // Debug.Log($"{name}: {Application.isPlaying}, {this == null}, {isActiveAndEnabled}");
        // const double epsilon = 0.01;
        // if (stoppedDirector.time < stoppedDirector.duration - epsilon)
        //     return;

        if (isQuitting || this == null || stoppedDirector == null || !isActiveAndEnabled) return;
        currentCallback?.Invoke(new TimelineCallbackEventOptions { });
    }

    private void OnApplicationQuit()
    {
        isQuitting = true;
    }
}
