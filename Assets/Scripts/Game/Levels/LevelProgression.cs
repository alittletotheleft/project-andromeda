using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Level Progression", menuName = "ScriptableObjects/Data/Level Progression")]
public class LevelProgression : ScriptableObject
{
    public List<LevelData> levels;
}