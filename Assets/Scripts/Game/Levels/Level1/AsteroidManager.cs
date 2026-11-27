using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField] private GameObject asteroid;
    [SerializeField] private Transform asteroidSpawnPoint;

    [Header("Asteroid Properties")]
    [SerializeField] private Vector2 asteroidMoveSpeedRange = new(10f, 30f);
    [SerializeField] private float asteroidSpawnXOffset = 5f;

    public void SpawnAsteroid(float normalizedCount)
    {
        Asteroid newAsteroid = Instantiate(asteroid).GetComponent<Asteroid>();

        Vector3 newPosition;
        if (Random.Range(0, 2) == 0)
        {
            newPosition = new(
                asteroidSpawnPoint.position.x + asteroidSpawnXOffset,
                asteroidSpawnPoint.position.y,
                asteroidSpawnPoint.position.z
            );
        }
        else
        {
            newPosition = new(
                asteroidSpawnPoint.position.x - asteroidSpawnXOffset,
                asteroidSpawnPoint.position.y,
                asteroidSpawnPoint.position.z
            );
        }

        float newSpeed = Mathf.Lerp(
            asteroidMoveSpeedRange.x, asteroidMoveSpeedRange.y, normalizedCount
        );

        newAsteroid.Initialize(newPosition, newSpeed);
    }
}
