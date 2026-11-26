using System.Collections;
using UnityEngine;
using UnityEngine.Timeline;

public class Level1Manager : LevelManager
{
    [Header("Interfaces")]
    [SerializeField] private GameObject hackedInterface;
    [SerializeField] private GameObject asteroidNavigationInterface;
    [SerializeField] private GameObject shipFuelInterface;
    private SteeringWheel steeringWheel;

    [Header("Level Configurations")]
    [SerializeField] private AsteroidManager _AsteroidManager;
    // [SerializeField] private VoidEvent _AsteroidHit;
    // [SerializeField] private VoidEvent _AsteroidDodge;
    [SerializeField] private VoidEvent _LevelComplete;
    [SerializeField] private VoidEvent _GameOver;
    [SerializeField] private TimelineAsset introScene;
    [SerializeField] private TimelineAsset outroScene;
    [SerializeField] private int lives = 3;
    [SerializeField] private int asteroidMaxCount = 8;
    // [SerializeField] private float asteroidTiltStrength = 10.0f;

    private Asteroid currentAsteroid;
    private int asteroidCount;

    public override void StartLevel()
    {
        _ShipScreens.navigationScreen.Load(asteroidNavigationInterface);
        _ShipScreens.fuelScreen.Load(shipFuelInterface);
        steeringWheel = _ShipComponents.steeringWheel;
        steeringWheel.Activate();

        currentAsteroid = null;
        asteroidCount = 0;

        // StartCoroutine(StartAsteroids());
        SpawnAsteroid();
    }

    public override void EndLevel()
    {
        if (!_GameState.isGameRunning) return;
    }

    private IEnumerator PlayIntro()
    {
        yield return null;
    }

    private IEnumerator PlayOutro()
    {
        yield return null;
        _LevelComplete.Invoke();
    }

    private void SpawnAsteroid()
    {
        if (!_GameState.isGameRunning) return;
        
        if (asteroidCount >= asteroidMaxCount)
        {
            _LevelComplete.Invoke();
            return;
        }

        GameObject asteroidObject = _AsteroidManager.SpawnAsteroid();
        currentAsteroid = asteroidObject.GetComponent<Asteroid>();
        asteroidCount++;
    }

    public void OnAsteroidHit()
    {
        if (!_GameState.isGameRunning) return;
        
        lives--;
        if (lives <= 0)
        {
            _GameOver.Invoke();
            return;
        }
        SpawnAsteroid();
    }

    public void OnAsteroidDodge()
    {
        if (!_GameState.isGameRunning) return;
        SpawnAsteroid();
    }
}
