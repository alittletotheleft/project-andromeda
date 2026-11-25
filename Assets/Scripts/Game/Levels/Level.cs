using UnityEngine;
using UnityEngine.Timeline;

[CreateAssetMenu(fileName = "New Level Data", menuName = "ScriptableObjects/Level Data")]
public class LevelData : ScriptableObject
{
    public int id = 0;
    public float length = 60.0f;
    public TimelineAsset introTimeline;
    public TimelineAsset outroTimeline;
}
