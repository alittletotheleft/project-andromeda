using System;
using UnityEngine;

[Serializable]
public struct LevelSequence
{
    public Level level;
    public float preDelay; 
    public float postDelay; 
}

public class LevelsManager : MonoBehaviour
{
    [SerializeField] private GameState gameState;
    [SerializeField] private LevelSequence[] levelSequences;
    
    public void StartLevel(Level level)
    {
        // Set current level
        // Play level intro
    }

    public void EndLevel()
    {
        // Get current level
        // Play level outro

        // Do something
    }
}
