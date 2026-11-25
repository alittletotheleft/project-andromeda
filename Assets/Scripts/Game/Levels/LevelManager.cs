using UnityEngine;

public abstract class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelData levelData;
    
    public abstract void StartLevel();
    public abstract void EndLevel();
}
