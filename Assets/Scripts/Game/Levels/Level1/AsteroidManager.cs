using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField] private AsteroidEvent _AsteroidSpawn;
    [SerializeField] private GameObject asteroid;
    [SerializeField] private Transform asteroidSpawnPoint;

    [Header("Asteroid Properties")]
    [SerializeField] private Vector2 asteroidMoveSpeedRange = new(10f, 30f);
    [SerializeField] private float asteroidSpawnXOffset = 5f;
    [SerializeField] private float baseFlipChance = 0.5f;
    [SerializeField] private Vector2 flipChanceClamp = new(0.1f, 0.9f);
    [SerializeField] private float flipChancePunish = 0.1f;
    private float flipChance;

    public void Awake()
    {
        flipChance = baseFlipChance;
    }

    public void SpawnAsteroid(float normalizedCount)
    {
        Asteroid newAsteroid = Instantiate(asteroid).GetComponent<Asteroid>();

        // Weighted coin flipping
        // > Repeated occurrences of one side decrease its chances later on
        // > Encourages even split of sides for more fun... ideally
        flipChance = Mathf.Clamp(flipChance, flipChanceClamp.x, flipChanceClamp.y);
        // Debug.Log($"{name}: Current chance of asteroid spawning on left: {flipChance*100f}%");
        Vector3 newPosition;
        if (Random.value < flipChance)
        {
            newPosition = new(
                asteroidSpawnPoint.position.x - asteroidSpawnXOffset,
                asteroidSpawnPoint.position.y,
                asteroidSpawnPoint.position.z
            );
            if (flipChance > 0.5f)
                flipChance = baseFlipChance;
            else
                flipChance -= flipChancePunish;
        }
        else
        {
            newPosition = new(
                asteroidSpawnPoint.position.x + asteroidSpawnXOffset,
                asteroidSpawnPoint.position.y,
                asteroidSpawnPoint.position.z
            );
            if (flipChance < 0.5f)
                flipChance = baseFlipChance;
            else
                flipChance += flipChancePunish;
        }

        float newSpeed = Mathf.Lerp(
            asteroidMoveSpeedRange.x, asteroidMoveSpeedRange.y, normalizedCount
        );

        newAsteroid.Initialize(newPosition, newSpeed);
        Vector3 normalizedPosition = newPosition;
        normalizedPosition.x = newPosition.x / asteroidSpawnXOffset;
        _AsteroidSpawn.Invoke(new AsteroidEventOptions { normalizedPosition = normalizedPosition });
    }
}
