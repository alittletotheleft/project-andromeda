using System;
using UnityEngine;

public class Level3Manager : LevelManager
{
    [Header("Screen Interfaces")]
    [SerializeField] private GameObject temperatureInterface;
    [SerializeField] private GameObject oxygenInterface;
    [SerializeField] private GameObject healthInterface;
    [SerializeField] private GameObject timerInterface;
    
    [Header("Damage Settings")]
    [SerializeField] private float healthReduction = 5f;
    [Tooltip("How often damage is applied in seconds (e.g. 1.0 = every second)")]
    [SerializeField] private float damageInterval = 1f;

    [Header("Audio")]
    [SerializeField] private MusicEvent _MusicPlay;
    [SerializeField] private MusicEvent _MusicAllStop;
    [SerializeField] private MusicData music;

    private float damageTimer;
    private bool levelEnded = false;

    private L3HealthManager _HealthManager;
    private TemepratureManager _TemepratureManager;
    private OxygenManager _OxygenManager;
    private TimerManager _TimerManager;

    public void Update()
    {
        if (levelEnded || _TimerManager == null || _TemepratureManager == null || _OxygenManager == null) return;

        if (_TimerManager.IsTimeOver() || _TemepratureManager.IsDead() || _OxygenManager.IsDead())
        {
            EndLevel();
            return;
        }

        // damage tick
        damageTimer += Time.deltaTime;
        if (damageTimer >= damageInterval)
        {
            damageTimer = 0f;
            ApplyPeriodicDamage(_TemepratureManager);
            ApplyPeriodicDamage(_OxygenManager);
        }
    }
    
    public override void StartLevel()
    {
        // 1. Reset state flags so the level runs fresh
        levelEnded = false;
        damageTimer = 0f;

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
        damageTimer = 0f;

        LoadMenuInterface();
        LoadScreens();
        FetchComponents();
        StartScreens();

        _MusicPlay.Invoke(new MusicEventOptions {
            data = music, crossfadeDuration = music.CrossfadeDuration
        });
    }

    private void LoadScreens()
    {
        _ShipScreens.temperatureScreen.Load(temperatureInterface);
        _ShipScreens.oxygenScreen.Load(oxygenInterface);
        _ShipScreens.fuelScreen.Load(healthInterface);
        _ShipScreens.navigationScreen.Load(timerInterface);
    }

    private void FetchComponents()
    {
        // Fetch components from the spawned screen instances
        _TemepratureManager = _ShipScreens.temperatureScreen.GetComponentInChildren<TemepratureManager>();
        _OxygenManager      = _ShipScreens.oxygenScreen.GetComponentInChildren<OxygenManager>();
        _HealthManager      = _ShipScreens.fuelScreen.GetComponentInChildren<L3HealthManager>();
        _TimerManager       = _ShipScreens.navigationScreen.GetComponentInChildren<TimerManager>();
    }
    
    private void StartScreens()
    {
        if (_HealthManager != null) _HealthManager.StartScreen();
        if (_TemepratureManager != null) _TemepratureManager.StartScreen();
        if (_OxygenManager != null) _OxygenManager.StartScreen();
        if (_TimerManager != null) _TimerManager.StartScreen();
    }

    private void StopScreens()
    {
        // Stop screen coroutines from continuing after death
        if (_TemepratureManager != null) _TemepratureManager.activateScreen = false;
        if (_OxygenManager != null) _OxygenManager.activateScreen = false;
        if (_TimerManager != null) _TimerManager.activateScreen = false;
    }

    public override void EndLevel() 
    {
        if (levelEnded) return;
        levelEnded = true;

        StopScreens();

        if (_TimerManager != null && _TimerManager.IsTimeOver())
        {
            _MusicAllStop.Invoke(new MusicEventOptions {
                crossfadeDuration = 1f
            });
            _TimelinePlay.Invoke(new TimelineEventOptions {
                sequence = outroScene, callback = OnLevelComplete 
            });
        }
        else if ((_TemepratureManager != null && _TemepratureManager.IsDead()) || 
                 (_OxygenManager != null && _OxygenManager.IsDead()) || 
                 (_HealthManager != null && _HealthManager.IsHealthGone()))
        {
            _GameOver.Invoke();
        }
        else
        {
            Debug.Log("Keys keys keys o algo o algo aaaahhhhhh");
        }
    }

    public void OnLevelComplete(TimelineCallbackEventOptions options)
    {
        _LevelComplete.Invoke();
    }

    private void ApplyPeriodicDamage(IHealthDamageable damageable)
    {
        if (damageable != null && damageable.IsDamaged())
        {
            ReduceHealth();
        }
    }

    private void ReduceHealth()
    {
        if (_HealthManager == null) return;

        _HealthManager.DecreaseHealth(healthReduction);
        if (_HealthManager.IsHealthGone()) 
        {
            EndLevel();
        }
    }
}