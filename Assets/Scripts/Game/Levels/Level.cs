using UnityEngine;
using UnityEngine.Timeline;

[CreateAssetMenu(fileName = "New Level", menuName = "ScriptableObjects/Level")]
public class Level : ScriptableObject
{
    public int id = 0;
    public float length = 60.0f;
    public TimelineAsset introTimeline;
    public TimelineAsset outroTimeline;
}
