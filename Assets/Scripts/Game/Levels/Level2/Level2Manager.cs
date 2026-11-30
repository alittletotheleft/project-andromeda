using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Timeline;

public class Level2Manager : LevelManager
{
    [Header("Interfaces")]
    [SerializeField] private GameObject navSequenceInterface;
    [SerializeField] private GameObject mapInterface;
    [SerializeField] private GameObject missionDetailsInterface;
    [SerializeField] private GameObject shipHealthInterface;

    [Header("Audio")]
    [SerializeField] private MusicEvent _MusicPlay;
    [SerializeField] private MusicEvent _MusicAllStop;
    [SerializeField] private MusicData music;

    private NavSequenceManager _navSequenceManager;
    private MapInterfaceManager _mapInterfaceManager;

    private bool levelEnded = false;

    public void Update()
    {
        if (levelEnded || _navSequenceManager == null) return;
        if (_navSequenceManager.IsWin || _navSequenceManager.LifeCount <= 0)
        {
            EndLevel();
        }
    }

    public override void StartLevel()
    {
        _TimelinePlay.Invoke(new TimelineEventOptions {
           sequence = introScene, callback = Initialize 
        });
    }

    private void Initialize(TimelineCallbackEventOptions options)
    {
        LoadMenuInterface();
        LoadScreens();
        FetchComponents();
        StartCoroutine(StartScreensNextFrame());
        _MusicPlay.Invoke(new MusicEventOptions {
            data = music, crossfadeDuration = music.CrossfadeDuration
        });
    }

    private IEnumerator StartScreensNextFrame()
    {
        yield return null;
        StartScreens();
    }

    public override void EndLevel()
    {
        if (levelEnded) return;
        levelEnded = true;

        if (_navSequenceManager.IsWin)
        {
            _TimelinePlay.Invoke(new TimelineEventOptions {
                sequence = outroScene, callback = OnLevelComplete 
            });
        }
        else
        {
            _GameOver.Invoke();
        }
    }

    public void OnLevelComplete(TimelineCallbackEventOptions options)
    {
        _MusicAllStop.Invoke(new MusicEventOptions {
            crossfadeDuration = 1f
        });
        _LevelComplete.Invoke();
    }

    private void LoadScreens()
    {
        _ShipScreens.fuelScreen.Load(navSequenceInterface);
        _ShipScreens.navigationScreen.Load(mapInterface);
        _ShipScreens.temperatureScreen.Load(missionDetailsInterface);
        _ShipScreens.oxygenScreen.Load(shipHealthInterface);
    }

    private void FetchComponents()
    {
        _navSequenceManager = _ShipScreens.fuelScreen.GetComponentInChildren<NavSequenceManager>(true);
        _mapInterfaceManager = _ShipScreens.navigationScreen.GetComponentInChildren<MapInterfaceManager>(true);
    }

    private void StartScreens()
    {
        FetchComponents();
        if (_navSequenceManager == null) return;

        _navSequenceManager.OnOffsetChanged -= HandleOffsetChanged;
        _navSequenceManager.OnOffsetChanged += HandleOffsetChanged;

        _navSequenceManager.LifeCount = 3;
        _navSequenceManager.StartScreen();
    }

    private void HandleOffsetChanged(int newOffset)
    {
        if (_mapInterfaceManager == null) return;

        _mapInterfaceManager.ClearErrors();

        for (int j = 0; j < newOffset; j++)
        {
            _mapInterfaceManager.SpawnErrorInMap();
        }
    }

    private void OnDestroy()
    {
        if (_navSequenceManager != null)
        {
            _navSequenceManager.OnOffsetChanged -= HandleOffsetChanged;
        }
    }
}