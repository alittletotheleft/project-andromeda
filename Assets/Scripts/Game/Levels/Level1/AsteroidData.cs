using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Asteroid Data", menuName = "ScriptableObjects/Levels/1/AsteroidData")]
public class AsteroidData : ScriptableObject
{
    public Vector3 currentAsteroidPosition;
}
