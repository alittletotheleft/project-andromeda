using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PhaseInterface
{
    [SerializeField] private List<GameObject> screenInterfaces = new List<GameObject>();
    private int currentIndex = 0;

    public int Count => screenInterfaces != null ? screenInterfaces.Count : 0;

    public GameObject GetScreenInterface()
    {
        if (screenInterfaces == null || screenInterfaces.Count == 0) return null;
        return screenInterfaces[Mathf.Clamp(currentIndex, 0, screenInterfaces.Count - 1)];
    }

    public void NextDisplay()
    {
        if (screenInterfaces == null || screenInterfaces.Count == 0) return;
        currentIndex = (currentIndex + 1) % screenInterfaces.Count;
    }

    public void ResetIndex()
    {
        currentIndex = 0;
    }
}

[System.Serializable]
public class Phase
{
    public PhaseInterface topLeftScreen = new PhaseInterface();     // Fuel
    public PhaseInterface topRightScreen = new PhaseInterface();    // Navigation
    public PhaseInterface bottomLeftScreen = new PhaseInterface();  // Temperature
    public PhaseInterface bottomRightScreen = new PhaseInterface(); // Oxygen
}

public class Level4Manager : LevelManager
{
    public static Level4Manager Instance { get; private set; }

    [Header("Phases Configuration")]
    [SerializeField] private Phase phase1;
    [SerializeField] private Phase phase2;
    [SerializeField] private Phase phase3;

    [Header("Level Events & Settings")]
    [SerializeField] private VoidEvent _LevelComplete;
    [SerializeField] private VoidEvent _GameOver;
    [SerializeField] private float maxHealth = 100f;

    private float currentHealth;
    private int currentPhaseIndex = 0;
    private readonly Dictionary<ScreenSlot, ScreenNode> activeScreens = new Dictionary<ScreenSlot, ScreenNode>();

    private void Awake()
    {
        Instance = this;
    }

    public override void StartLevel()
    {
        currentHealth = maxHealth;
        currentPhaseIndex = 0;

        LoadMenuInterface();
        LoadPhase(currentPhaseIndex);
    }

    public Phase GetCurrentPhase() => currentPhaseIndex switch
    {
        0 => phase1,
        1 => phase2,
        2 => phase3,
        _ => null
    };

    private void LoadPhase(int phaseIndex)
    {
        currentPhaseIndex = phaseIndex;
        Phase phase = GetCurrentPhase();

        if (phase == null)
        {
            EndLevel();
            _LevelComplete?.Invoke();
            return;
        }

        // Top: Fuel, Nav
        LoadSlot(ScreenSlot.TopLeft, _ShipScreens.fuelScreen, phase.topLeftScreen);
        LoadSlot(ScreenSlot.TopRight, _ShipScreens.navigationScreen, phase.topRightScreen);

        // Bottom: Temperature, Oxygen
        LoadSlot(ScreenSlot.BottomLeft, _ShipScreens.temperatureScreen, phase.bottomLeftScreen);
        LoadSlot(ScreenSlot.BottomRight, _ShipScreens.oxygenScreen, phase.bottomRightScreen);
    }

    private void LoadSlot(ScreenSlot slot, ShipScreen display, PhaseInterface phaseInterface)
    {
        UnbindSlot(slot);

        if (phaseInterface == null || display == null) return;
        GameObject prefab = phaseInterface.GetScreenInterface();
        if (prefab == null) return;

        display.Load(prefab);

        Transform spawnedCanvas = display.transform.GetChild(display.transform.childCount - 1);
        ScreenNode screen = spawnedCanvas.GetComponent<ScreenNode>();
        if (screen == null)
        {
            screen = spawnedCanvas.gameObject.AddComponent<ScreenNode>();
        }

        if (spawnedCanvas.TryGetComponent(out Canvas canvas) && canvas.renderMode == RenderMode.WorldSpace && canvas.worldCamera == null)
        {
            canvas.worldCamera = Camera.main;
        }

        screen.Initialize(slot);
        screen.OnNextDisplayRequested += HandleNextDisplayRequested;
        screen.OnPhaseAdvanceRequested += HandlePhaseAdvanceRequested;
        screen.OnScreenCompleted += HandleScreenCompleted;
        screen.OnDamageTriggered += DealDamage;

        activeScreens[slot] = screen;
        screen.StartModules();
    }

    private void UnbindSlot(ScreenSlot slot)
    {
        if (activeScreens.TryGetValue(slot, out ScreenNode existing) && existing != null)
        {
            existing.OnNextDisplayRequested -= HandleNextDisplayRequested;
            existing.OnPhaseAdvanceRequested -= HandlePhaseAdvanceRequested;
            existing.OnScreenCompleted -= HandleScreenCompleted;
            existing.OnDamageTriggered -= DealDamage;
            existing.CleanupModules();
        }
        activeScreens.Remove(slot);
    }

    public ScreenSlot? GetSlotForTransform(Transform childTransform)
    {
        ShipScreen shipScreen = childTransform.GetComponentInParent<ShipScreen>();
        if (shipScreen == null || _ShipScreens == null) return null;

        // Top: Fuel, Nav | Bottom: Temperature, Oxygen
        if (shipScreen == _ShipScreens.fuelScreen) return ScreenSlot.TopLeft;
        if (shipScreen == _ShipScreens.navigationScreen) return ScreenSlot.TopRight;
        if (shipScreen == _ShipScreens.temperatureScreen) return ScreenSlot.BottomLeft;
        if (shipScreen == _ShipScreens.oxygenScreen) return ScreenSlot.BottomRight;

        return null;
    }

    private ShipScreen GetShipScreen(ScreenSlot slot) => slot switch
    {
        ScreenSlot.TopLeft => _ShipScreens.fuelScreen,
        ScreenSlot.TopRight => _ShipScreens.navigationScreen,
        ScreenSlot.BottomLeft => _ShipScreens.temperatureScreen,
        ScreenSlot.BottomRight => _ShipScreens.oxygenScreen,
        _ => null
    };

    private PhaseInterface GetPhaseInterface(Phase phase, ScreenSlot slot)
    {
        if (phase == null) return null;
        return slot switch
        {
            ScreenSlot.TopLeft => phase.topLeftScreen,
            ScreenSlot.TopRight => phase.topRightScreen,
            ScreenSlot.BottomLeft => phase.bottomLeftScreen,
            ScreenSlot.BottomRight => phase.bottomRightScreen,
            _ => null
        };
    }

    public void RequestNextDisplay(ScreenSlot slot)
    {
        Phase current = GetCurrentPhase();
        PhaseInterface phaseInterface = GetPhaseInterface(current, slot);
        ShipScreen shipScreen = GetShipScreen(slot);

        if (phaseInterface == null || shipScreen == null || phaseInterface.Count <= 1)
        {
            return;
        }

        phaseInterface.NextDisplay();
        LoadSlot(slot, shipScreen, phaseInterface);
    }

    public void AdvancePhase()
    {
        currentPhaseIndex++;
        LoadPhase(currentPhaseIndex);
    }

    public void DealDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            EndLevel();
            _GameOver?.Invoke();
        }
    }

    private void HandleNextDisplayRequested(ScreenSlot slot) => RequestNextDisplay(slot);
    private void HandlePhaseAdvanceRequested(ScreenSlot slot) => AdvancePhase();
    public void HandleScreenCompleted(ScreenSlot slot) => RequestNextDisplay(slot);

    public override void EndLevel()
    {
        foreach (ScreenSlot slot in new List<ScreenSlot>(activeScreens.Keys))
        {
            UnbindSlot(slot);
        }
        activeScreens.Clear();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}