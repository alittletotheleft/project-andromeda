using System;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class ScreenCueBehaviour : PlayableBehaviour
{
    [SerializeField] private string testMessage = "Hello world!";
    private bool hasTriggered;

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (!hasTriggered && info.weight > 0f)
        {
            hasTriggered = true;
            // _Test?.Invoke();
            Debug.Log(testMessage);
        }
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        hasTriggered = false;
    }
}