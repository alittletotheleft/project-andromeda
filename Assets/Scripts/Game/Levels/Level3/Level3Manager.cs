using System;
using UnityEngine;

public class Level3Manager : LevelManager
{
    [Space]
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

    public void Awake()
    {
        // Left empty - components are fetched after Load() in StartLevel()
    }

    public void Update()
    {
        // Don't run checks if level is already over or screens aren't loaded yet
        if (levelEnded || _TimerManager == null) return;

        // 1. Instant game-over checks (every frame)
        if (_TimerManager.IsTimeOver() || _TemepratureManager.IsDead() || _OxygenManager.IsDead())
        {
            EndLevel();
            return;
        }

        // 2. Periodic damage tick (every X seconds)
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
        // I have deicded to keep the comments as a scarringse;
        damageTimer = 0f;

        LoadMenuInterface();
        _ShipScreens.temperatureScreen.Load(temperatureInterface);
        _ShipScreens.oxygenScreen.Load(oxygenInterface);
        _ShipScreens.fuelScreen.Load(healthInterface);
        _ShipScreens.navigationScreen.Load(timerInterface);

        // Fetch components from the newly spawned screen instances
        _TemepratureManager = _ShipScreens.temperatureScreen.GetComponentInChildren<TemepratureManager>();
        _OxygenManager      = _ShipScreens.oxygenScreen.GetComponentInChildren<OxygenManager>();
        _HealthManager      = _ShipScreens.fuelScreen.GetComponentInChildren<L3HealthManager>();
        _TimerManager       = _ShipScreens.navigationScreen.GetComponentInChildren<TimerManager>();

        StartScreens();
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

        Debug.Log("Level 3 Ended");
        // Add your level-end logic here (e.g., notify GameManager)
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