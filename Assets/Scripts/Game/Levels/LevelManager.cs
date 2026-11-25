using UnityEngine;

public abstract class LevelManager : MonoBehaviour
{
    [Header("Data")]
    // [SerializeField] private protected LevelData _LevelData;
    [SerializeField] private protected GameState _GameState;
    [SerializeField] private protected ShipScreens _ShipScreens;
    [SerializeField] private protected ShipComponents _ShipComponents;
    [SerializeField] private protected string levelString;
    [SerializeField] private protected string nextLevelString;

    public string GetLevel() { return levelString; }
    public string GetNextLevel() { return nextLevelString; }

    public abstract void StartLevel();
    public abstract void EndLevel();
}
