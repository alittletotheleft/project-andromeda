using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
class Phase
{
    [SerializeField] private GameObject _p1;
    [SerializeField] private GameObject _p2;
    [SerializeField] private GameObject _p3;
    public int _currentPhase { get; private set; } = 1;

    public GameObject GetInterface()
    {
        return _currentPhase switch
        {
            1 => _p1,
            2 => _p2,
            3 => _p3,
            _ => _p1
        };
    }

    public void ResetPhase()
    {
        _currentPhase = 1;
    }

    public void NextPhase()
    {
        _currentPhase = (_currentPhase % 3) + 1;
    }
}

[RequireComponent(typeof(SimonSaysManager))]
public class Level4Manager : LevelManager
{
    [SerializeField] private Phase fuelInterface;
    [SerializeField] private Phase navInterface;
    [SerializeField] private Phase temperatureInterface;
    [SerializeField] private Phase oxygenInterface;
    [SerializeField] private GameObject hackedOverheadInterface;
    [SerializeField] private GameObject hackedSideInterface;
    
    [Header("Managers")]
    [SerializeField] private SimonSaysManager _simonSaysManager;
    private P1InitialUpload _p1InitialUpload;

    [Header("Audio")]
    [SerializeField] private MusicEvent _MusicPlay;
    [SerializeField] private MusicEvent _MusicAllStop;
    [SerializeField] private MusicData music;

    private bool levelEnded = false;

    public override void StartLevel()
    {
        levelEnded = false;

        if (_simonSaysManager == null)
        {
            _simonSaysManager = GetComponent<SimonSaysManager>();
        }

        if (DEBUG_skipIntroScene)
        {
            Initialize(default);
            return;
        }

        _TimelinePlay.Invoke(new TimelineEventOptions {
            sequence = introScene, callback = Initialize 
        });
    }

    private void Initialize(TimelineCallbackEventOptions options)
    {
        levelEnded = false;
        LoadMenuInterface();

        // Always ensure phases reset back to Phase 1 on restart
        fuelInterface.ResetPhase();
        navInterface.ResetPhase();
        temperatureInterface.ResetPhase();
        oxygenInterface.ResetPhase();

        ScreenStartup();

        _ShipScreens.fuelScreen.Load(hackedOverheadInterface);
        _ShipScreens.temperatureScreen.Load(hackedSideInterface);
        _ShipScreens.oxygenScreen.Load(hackedSideInterface);

        _MusicPlay.Invoke(new MusicEventOptions {
            data = music, crossfadeDuration = music.CrossfadeDuration
        });
    }

    private void OnDisable()
    {
        UnsubscribeEvents(navInterface._currentPhase);
    }

    public override void EndLevel()
    {
        if (levelEnded) return;
        levelEnded = true;

        UnsubscribeEvents(navInterface._currentPhase);

        if (_simonSaysManager != null)
        {
            _simonSaysManager.StopGame();
        }

        _GameOver.Invoke();
    }

    private void ScreenStartup()
    {
        LoadScreens();
        StartCoroutine(StartScreensNextFrame());
    }

    private IEnumerator StartScreensNextFrame()
    {
        yield return null;
        FetchComponents();
        StartScreens();
    }

    private void LoadScreens()
    {
        LoadIfNotNull(_ShipScreens.navigationScreen, navInterface);
        LoadIfNotNull(_ShipScreens.temperatureScreen, temperatureInterface);
        LoadIfNotNull(_ShipScreens.oxygenScreen, oxygenInterface);
        LoadIfNotNull(_ShipScreens.fuelScreen, fuelInterface);
    }

    private void LoadIfNotNull(ShipScreen screen, Phase phase)
    {
        GameObject ui = phase.GetInterface();
        if (ui != null)
        {
            screen.Load(ui);
        }
    }

    private void FetchComponents()
    {
        int currPhase = navInterface._currentPhase;
        
        if (currPhase == 1)
        {
            _p1InitialUpload = _ShipScreens.navigationScreen.GetComponentInChildren<P1InitialUpload>(true);
        }
        else if (currPhase == 2)
        {
            if (_simonSaysManager != null)
            {
                _simonSaysManager.ClearScreens();
                _simonSaysManager.AddScreen(_ShipScreens.temperatureScreen.GetComponentInChildren<P2SimonScreen>(true));
                _simonSaysManager.AddScreen(_ShipScreens.fuelScreen.GetComponentInChildren<P2SimonScreen>(true));
                _simonSaysManager.AddScreen(_ShipScreens.navigationScreen.GetComponentInChildren<P2SimonScreen>(true));
                _simonSaysManager.AddScreen(_ShipScreens.oxygenScreen.GetComponentInChildren<P2SimonScreen>(true));
            }
        }
    }

    private void SubscribeEvents(int phase)
    {
        if (phase == 1 && _p1InitialUpload != null)
        {
            _p1InitialUpload.OnNextPhase -= NextPhase;
            _p1InitialUpload.OnNextPhase += NextPhase;
        }
        else if (phase == 2 && _simonSaysManager != null)
        {
            _simonSaysManager.OnSimonSaysCompleted -= NextPhase;
            _simonSaysManager.OnSimonSaysCompleted += NextPhase;

            _simonSaysManager.OnSimonSaysFailed -= EndLevel;
            _simonSaysManager.OnSimonSaysFailed += EndLevel;
        }
    }

    private void UnsubscribeEvents(int phase)
    {
        if (phase == 1 && _p1InitialUpload != null)
        {
            _p1InitialUpload.OnNextPhase -= NextPhase;
        }
        else if (phase == 2 && _simonSaysManager != null)
        {
            _simonSaysManager.OnSimonSaysCompleted -= NextPhase;
            _simonSaysManager.OnSimonSaysFailed -= EndLevel;
        }
    }

    private void StartScreens()
    {
        SubscribeEvents(navInterface._currentPhase);

        if (navInterface._currentPhase == 1 && _p1InitialUpload != null)
        {
            _p1InitialUpload.StartScreen();
        }
        else if (navInterface._currentPhase == 2 && _simonSaysManager != null)
        {
            _simonSaysManager.StartGame();
        }
    }

    private void NextPhase()
    {
        UnsubscribeEvents(navInterface._currentPhase);

        fuelInterface.NextPhase();
        navInterface.NextPhase();
        oxygenInterface.NextPhase();
        temperatureInterface.NextPhase();

        if (fuelInterface._currentPhase == 3)
        {
            _MusicAllStop.Invoke(new MusicEventOptions {
                crossfadeDuration = 1f
            });
            _TimelinePlay.Invoke(new TimelineEventOptions {
                sequence = outroScene, callback = OnLevelComplete 
            });
            return;
        }

        ScreenStartup();
    }

    public void OnLevelComplete(TimelineCallbackEventOptions options)
    {
        _LevelComplete.Invoke();
    }
}