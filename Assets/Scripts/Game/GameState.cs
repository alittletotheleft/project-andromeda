using System;
using UnityEngine;

[Serializable]
public struct CurrentLevel
{
    public LevelData data;
    public LevelManager manager;
}

[CreateAssetMenu(fileName = "Game State", menuName = "ScriptableObjects/Data/Game State")]
public class GameState : ScriptableObject
{
    public CurrentLevel currentLevel;
    public int health;
    public int fuel;
    public int temperature;
    public int oxygen;
    public bool isGameRunning;

    public void Initialize()
    {
        isGameRunning = false;
    }
}
