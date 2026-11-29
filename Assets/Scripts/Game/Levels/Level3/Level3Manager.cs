using System;
using Unity.VisualScripting;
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

    private float damageTimer;
    private bool levelEnded = false;

    private L3HealthManager _HealthManager;
    private TemepratureManager _TemepratureManager;
    private OxygenManager _OxygenManager;
    private TimerManager _TimerManager;

    public void Update()
    {
        if (levelEnded || _TimerManager == null) return;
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
        // If you are seeing this, yes I vibed this because someone
        // decided to use prefabs to pass the fields which makes communciatoion between objects
        // impossible
        // I have deicded to keep the comments as a scarrings;
        // < RESPONSE FROM THE DEVELOPER: Lmao >

        damageTimer = 0f;
        _TimelinePlay.Invoke(new TimelineEventOptions {
           sequence = introScene, callback = Initialize 
        });
    }

    private void Initialize(TimelineCallbackEventOptions options)
    {
        LoadMenuInterface();
        LoadScreens();
        FetchComponents();
        StartScreens();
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
        // Fetch components from the newly spawned screen instances
        _TemepratureManager = _ShipScreens.temperatureScreen.GetComponentInChildren<TemepratureManager>();
        _OxygenManager      = _ShipScreens.oxygenScreen.GetComponentInChildren<OxygenManager>();
        _HealthManager      = _ShipScreens.fuelScreen.GetComponentInChildren<L3HealthManager>();
        _TimerManager       = _ShipScreens.navigationScreen.GetComponentInChildren<TimerManager>();
    }
    
    private void StartScreens()
    {
        _HealthManager.StartScreen();
        _TemepratureManager.StartScreen();
        _OxygenManager.StartScreen();
        _TimerManager.StartScreen();
    }

    public override void EndLevel() 
    {
        if (levelEnded) return;
        levelEnded = true;

        if (_TimerManager.IsTimeOver())
        {
            _TimelinePlay.Invoke(new TimelineEventOptions {
                sequence = outroScene, callback = OnLevelComplete 
            });
        }
        else if (_TemepratureManager.IsDead() || _OxygenManager.IsDead() || _HealthManager.IsHealthGone())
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
        _HealthManager.DecreaseHealth(healthReduction);
        if (_HealthManager.IsHealthGone()) 
        {
            EndLevel();
        }
    }
}