using UnityEngine;

[CreateAssetMenu(fileName = "Game State", menuName = "ScriptableObjects/Data/Game State")]
public class GameState : ScriptableObject
{
    public LevelData currentLevel;
    public int health;
    public int fuel;
    public int temperature;
    public int oxygen;
}
