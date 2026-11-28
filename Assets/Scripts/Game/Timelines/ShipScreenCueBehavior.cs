using System;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class ShipScreenCueBehavior : PlayableBehaviour
{
    public ShipScreenSlot shipScreenSlot;
    public GameObject shipInterface;
    private bool isLoaded;

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (isLoaded || info.weight <= 0) return;
        shipScreenSlot.Load(shipInterface);
        isLoaded = true;
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if (!isLoaded) return;
        isLoaded = false;
    }
}