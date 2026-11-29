using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ScreenButtonTrigger : MonoBehaviour
{
    public enum TriggerAction
    {
        NextDisplay,
        AdvancePhase,
        CompleteScreen
    }

    [Header("Action Settings")]
    [SerializeField] private TriggerAction action = TriggerAction.NextDisplay;
    [SerializeField] private float damageAmount = 0f;

    [Header("Slot Targeting")]
    [Tooltip("If enabled, automatically finds the slot from the parent ShipScreen. If disabled, uses Target Slot below.")]
    [SerializeField] private bool autoDetectSlot = true;
    [SerializeField] private ScreenSlot targetSlot = ScreenSlot.TopRight;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Execute);
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(Execute);
    }

    private void Execute()
    {
        ScreenNode screenNode = GetComponentInParent<ScreenNode>();
        ScreenSlot slot = GetTargetSlot(screenNode);

        if (damageAmount > 0f)
        {
            if (screenNode != null) screenNode.TriggerDamage(damageAmount);
            else Level4Manager.Instance?.DealDamage(damageAmount);
        }

        switch (action)
        {
            case TriggerAction.NextDisplay:
                if (screenNode != null)
                {
                    screenNode.RequestNextDisplay();
                }
                else if (Level4Manager.Instance != null)
                {
                    Level4Manager.Instance.RequestNextDisplay(slot);
                }
                break;

            case TriggerAction.AdvancePhase:
                if (screenNode != null) screenNode.RequestPhaseAdvance();
                else Level4Manager.Instance?.AdvancePhase();
                break;

            case TriggerAction.CompleteScreen:
                if (screenNode != null) screenNode.ReportCompletion();
                else Level4Manager.Instance?.HandleScreenCompleted(slot);
                break;
        }
    }

    private ScreenSlot GetTargetSlot(ScreenNode node)
    {
        if (!autoDetectSlot) return targetSlot;

        if (node != null) return node.AssignedSlot;

        if (Level4Manager.Instance != null)
        {
            ScreenSlot? detected = Level4Manager.Instance.GetSlotForTransform(transform);
            if (detected.HasValue) return detected.Value;
        }

        return targetSlot;
    }
}