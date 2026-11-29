using System.Collections;
using UnityEngine;
using UnityEngine.Timeline;

public class Level1Manager : LevelManager
{
    [Header("Interfaces")]
    [SerializeField] private GameObject hackedInterface;
    [SerializeField] private GameObject asteroidWarningInterface;
    [SerializeField] private GameObject asteroidNavigationInterface;
    [SerializeField] private GameObject shipFuelInterface;
    private Ship ship;
    private SteeringWheel steeringWheel;

    [Header("Level Configurations")]
    [SerializeField] private AsteroidManager _AsteroidManager;
    [SerializeField] private ShipEvent _ShipHit;
    [SerializeField] private VoidEvent _LevelComplete;
    [SerializeField] private VoidEvent _GameOver;
    [SerializeField] private int maxLives = 3;
    private int lives;
    [SerializeField] private int asteroidMaxCount = 8;
    private int asteroidCount;

    [Header("Timelines")]
    [SerializeField] private TimelineEvent _TimelinePlay;
    [SerializeField] private TimelineEvent _TimelineStop;
    [SerializeField] private TimelineAsset introScene;
    [SerializeField] private TimelineAsset outroScene;
    [SerializeField] private bool DEBUG_skipIntroScene = false;

    public override void StartLevel()
    {
        LoadMenuInterface();
        if (DEBUG_skipIntroScene)
        {
            StartAsteroidSpawning(new TimelineCallbackEventOptions { });
            return;
        }
        _TimelinePlay.Invoke(new TimelineEventOptions
        {
            sequence = introScene,
            callback = StartAsteroidSpawning
        });
    }

    public override void EndLevel()
    {
        if (!_GameState.isGameRunning) return;
    }

    private void StartAsteroidSpawning(TimelineCallbackEventOptions options)
    {
        _ShipScreens.navigationScreen.Load(asteroidNavigationInterface);
        _ShipScreens.fuelScreen.Load(asteroidWarningInterface);
        ship = _ShipComponents.ship;
        steeringWheel = _ShipComponents.steeringWheel;
        ship.Activate();
        steeringWheel.Activate();
        asteroidCount = 0;
        lives = maxLives;
        SpawnAsteroid();
    }

    private void SpawnAsteroid()
    {
        if (!_GameState.isGameRunning) return;

        if (asteroidCount >= asteroidMaxCount)
        {
            _LevelComplete.Invoke();
            return;
        }

        asteroidCount++;
        _AsteroidManager.SpawnAsteroid((asteroidCount - 1f) / (asteroidMaxCount - 1f));
    }

    public void OnAsteroidHit()
    {
        if (!_GameState.isGameRunning) return;

        lives--;
        _ShipHit.Invoke(new ShipEventOptions { normalizedHealth = (float)lives / maxLives });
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
