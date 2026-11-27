using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField] private GameObject asteroid;
    [SerializeField] private Transform asteroidSpawnPoint;
    [SerializeField] private float spawnXOffset = 5f;

    public GameObject SpawnAsteroid()
    {
        GameObject newAsteroid = Instantiate(asteroid);
        // newAsteroid.transform.position = asteroidSpawnPoint.position;

        int place = Random.Range(0, 2);
        if (place == 0)
            newAsteroid.transform.position = new (
                asteroidSpawnPoint.position.x + spawnXOffset,
                asteroidSpawnPoint.position.y,
                asteroidSpawnPoint.position.z
            );
        else
            newAsteroid.transform.position = new (
                asteroidSpawnPoint.position.x - spawnXOffset,
                asteroidSpawnPoint.position.y,
                asteroidSpawnPoint.position.z
            );
        return newAsteroid;
    }
}
