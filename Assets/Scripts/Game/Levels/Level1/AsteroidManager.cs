using System.Collections;
using UnityEngine;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField] private GameObject asteroid;
    [SerializeField] private Transform asteroidSpawnPoint;

    public GameObject SpawnAsteroid()
    {
        GameObject newAsteroid = Instantiate(asteroid);
        newAsteroid.transform.position = asteroidSpawnPoint.position;
        return newAsteroid;
    }
}
