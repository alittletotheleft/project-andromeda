using System;
using UnityEngine;

public enum ScreenSlot
{
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}

public interface IScreenLifecycle
{
    void StartScreen();
    void Cleanup();
}

public class ScreenNode : MonoBehaviour
{
    public event Action<ScreenSlot> OnNextDisplayRequested;
    public event Action<ScreenSlot> OnPhaseAdvanceRequested;
    public event Action<ScreenSlot> OnScreenCompleted;
    public event Action<float> OnDamageTriggered;

    public ScreenSlot AssignedSlot { get; private set; }

    private IScreenLifecycle[] lifecycleModules;
    private IHealthDamageable[] damageableModules;

    public void Initialize(ScreenSlot slot)
    {
        AssignedSlot = slot;
        RefreshModules();
    }

    public void RefreshModules()
    {
        lifecycleModules = GetComponentsInChildren<IScreenLifecycle>(true);
        damageableModules = GetComponentsInChildren<IHealthDamageable>(true);
    }

    public void StartModules()
    {
        if (lifecycleModules == null) RefreshModules();
        foreach (var module in lifecycleModules)
        {
            module?.StartScreen();
        }
    }

    public void CleanupModules()
    {
        if (lifecycleModules == null) return;
        foreach (var module in lifecycleModules)
        {
            module?.Cleanup();
        }
    }

    public bool IsAnyModuleDamaged()
    {
        if (damageableModules == null) return false;
        foreach (var module in damageableModules)
        {
            if (module != null && module.IsDamaged()) return true;
        }
        return false;
    }

    // Dispatch methods
    public void RequestNextDisplay() => OnNextDisplayRequested?.Invoke(AssignedSlot);
    public void RequestPhaseAdvance() => OnPhaseAdvanceRequested?.Invoke(AssignedSlot);
    public void ReportCompletion() => OnScreenCompleted?.Invoke(AssignedSlot);
    public void TriggerDamage(float amount) => OnDamageTriggered?.Invoke(amount);

    private void OnDestroy()
    {
        OnNextDisplayRequested = null;
        OnPhaseAdvanceRequested = null;
        OnScreenCompleted = null;
        OnDamageTriggered = null;
    }

    /// <summary>
    /// Helper to find the ScreenNode from any child transform in the prefab.
    /// </summary>
    public static ScreenNode FindInHierarchy(Transform child)
    {
        return child.GetComponentInParent<ScreenNode>();
    }
}

/// <summary>
/// Inherit from this class on any puzzle/screen script inside your prefabs
/// to easily communicate with Level4Manager.
/// </summary>
public abstract class ScreenModule : MonoBehaviour, IScreenLifecycle
{
    private ScreenNode cachedNode;

    protected ScreenNode Node
    {
        get
        {
            if (cachedNode == null)
            {
                cachedNode = GetComponentInParent<ScreenNode>();
            }
            return cachedNode;
        }
    }

    public virtual void StartScreen() { }
    public virtual void Cleanup() { }

    protected void RequestNextDisplay()
    {
        if (Node != null) Node.RequestNextDisplay();
        else Level4Manager.Instance?.RequestNextDisplay(ScreenSlot.TopLeft);
    }

    protected void ReportCompletion()
    {
        if (Node != null) Node.ReportCompletion();
        else Level4Manager.Instance?.HandleScreenCompleted(ScreenSlot.TopLeft);
    }

    protected void RequestPhaseAdvance()
    {
        if (Node != null) Node.RequestPhaseAdvance();
        else Level4Manager.Instance?.AdvancePhase();
    }

    protected void TriggerDamage(float amount)
    {
        if (Node != null) Node.TriggerDamage(amount);
        else Level4Manager.Instance?.DealDamage(amount);
    }
}