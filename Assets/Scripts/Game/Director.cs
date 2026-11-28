using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[RequireComponent(typeof(PlayableDirector))]
public class Director : MonoBehaviour
{
    [SerializeField] private PlayableDirector director;
    private Action<TimelineCallbackEventOptions> currentCallback;

    private void Awake()
    {
        currentCallback = null;
    }

    private void OnEnable()
    {
        director.stopped += OnDirectorStopped;
    }

    private void OnDisable()
    {
        director.stopped -= OnDirectorStopped;
    }

    public void OnTimelinePlay(TimelineEventOptions options)
    {
        currentCallback = options.callback;
        director.playableAsset = options.sequence;
        director.time = 0f;
        director.Play();
    }

    public void OnTimelineStop(TimelineEventOptions options)
    {
        director.Stop();
    }

    public void OnDirectorStopped(PlayableDirector stoppedDirector)
    {
        currentCallback?.Invoke(new TimelineCallbackEventOptions { });
    }
}
