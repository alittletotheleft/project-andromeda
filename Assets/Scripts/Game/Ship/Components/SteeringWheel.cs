using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class SteeringWheel : ShipComponent, IPointerDownHandler, IDragHandler,
    IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private SteeringWheelEvent _SteeringWheelChanged;
    [SerializeField] private float maxTurnAngle = 120.0f;
    [SerializeField] private float centerSpeed = 100.0f;

    [Header("Audio")]
    [SerializeField] private SoundEffectEvent _SoundEffectPlay;
    [SerializeField] private SoundEffectData grab;
    
    private float currentTurnAngle;
    private float lastTurnAngle;
    private bool isDragging;
    private bool isHovering;
    private Vector2 previousDirection;

    public override void Awake()
    {
        base.Awake();
        currentTurnAngle = 0.0f;
    }

    private void Update()
    {
        if (!isDragging && !Mathf.Approximately(currentTurnAngle, 0f))
        {
            currentTurnAngle = Mathf.MoveTowards(currentTurnAngle, 0f, centerSpeed * Time.deltaTime);
            Rotate();
            lastTurnAngle = currentTurnAngle;
        }
        else
        {
            if (Mathf.Abs(currentTurnAngle - lastTurnAngle) > 0.0001f)
            {
                _SteeringWheelChanged.Invoke(new SteeringWheelEventOptions
                {
                    normalizedTurn = currentTurnAngle / maxTurnAngle
                });
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!isHovering) return;

        _SoundEffectPlay.Invoke(new SoundEffectEventOptions {
            data = grab, position = transform.position
        });

        if (TryGetScreenDirection(eventData, out Vector2 direction))
        {
            isDragging = true;
            previousDirection = direction;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Debug.Log("Woooooow");
        
        if (!isActivated || !isDragging) return;

        // Debug.Log("Meow");

        if (TryGetScreenDirection(eventData, out Vector2 direction))
        {
            float deltaAngle = Vector2.SignedAngle(previousDirection, direction);
            currentTurnAngle = Mathf.Clamp(currentTurnAngle - deltaAngle, -maxTurnAngle, maxTurnAngle);
            Rotate();
            previousDirection = direction;
        }

        // Debug.Log($"{name}: currentTurnAngle: {currentTurnAngle}");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        isDragging = false;
    }

    private bool TryGetScreenDirection(PointerEventData eventData, out Vector2 direction)
    {
        Camera camera = eventData.pressEventCamera;
        if (camera == null)
        {
            direction = Vector2.zero;
            return false;
        }

        Vector3 wheelScreenCenter = camera.WorldToScreenPoint(transform.position);
        Vector2 delta = eventData.position - (Vector2)wheelScreenCenter;

        if (delta.sqrMagnitude < 25f)
        {
            direction = Vector2.zero;
            return false;
        }

        direction = delta.normalized;
        return true;
    }

    private void Rotate()
    {
        // wheelModel.transform.localRotation = Quaternion.Euler(0f, 0f, currentTurnAngle);
        transform.localRotation = Quaternion.Euler(0f, 0f, -currentTurnAngle);
    }
}