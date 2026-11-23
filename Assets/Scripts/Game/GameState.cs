using UnityEngine;

[CreateAssetMenu(fileName = "Game State", menuName = "ScriptableObjects/Game State")]
public class GameState : ScriptableObject
{
    public Level currentLevel;
    public int health;
    public int fuel;
    public int temperature;
    public int oxygen;
}
