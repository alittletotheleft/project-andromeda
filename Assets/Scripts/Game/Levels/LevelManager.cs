using UnityEngine;
using UnityEngine.Timeline;

public abstract class LevelManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private protected LevelData _LevelData;
    [SerializeField] private protected GameState _GameState;
    [SerializeField] private protected ShipScreens _ShipScreens;
    [SerializeField] private protected ShipComponents _ShipComponents;
    [SerializeField] private protected GameObject _MenuInterface;

    [Header("Level Configurations")]
    [SerializeField] private protected VoidEvent _GameOver;
    [SerializeField] private protected VoidEvent _LevelComplete;

    [Header("Timelines")]
    [SerializeField] private protected TimelineEvent _TimelinePlay;
    [SerializeField] private protected TimelineEvent _TimelineStop;
    [SerializeField] private protected TimelineAsset introScene;
    [SerializeField] private protected TimelineAsset outroScene;
    [SerializeField] private protected bool DEBUG_skipIntroScene = false;

    public LevelData GetData() { return _LevelData; }
    
    public void LoadMenuInterface() {_ShipScreens.menuScreen.Load(_MenuInterface); }

    public abstract void StartLevel();
    public abstract void EndLevel();
}
