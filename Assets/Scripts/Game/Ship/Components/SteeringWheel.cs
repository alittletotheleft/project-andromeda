using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class SteeringWheel : MonoBehaviour, IActivateable,
    IPointerDownHandler, IDragHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject wheelModel;
    [SerializeField] private float maxTurnAngle = 120.0f;
    [SerializeField] private float centerSpeed = 100.0f;
    private float currentTurnAngle;
    private bool isActivated;
    private bool isDragging;
    private bool isHovering;
    private Vector2 previousDirection;
    public float NormalizedSteering => Mathf.Clamp(currentTurnAngle / maxTurnAngle, -1f, 1f);

    private void Awake()
    {
        currentTurnAngle = 0.0f;
        isActivated = false;
    }

    private void Update()
    {
        if (!isDragging && !Mathf.Approximately(currentTurnAngle, 0f))
        {
            currentTurnAngle = Mathf.MoveTowards(currentTurnAngle, 0f, centerSpeed * Time.deltaTime);
            Rotate();
        }
        Debug.Log($"{name}: isActivated: {isActivated}, isHovering: {isHovering}, isDragging: {isDragging}");
    }

    public float GetTurnAngle()
    {
        return currentTurnAngle;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        // Debug.Log($"{name}: Some mouse hovering over.");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        // Debug.Log($"{name}: Some mouse stopped hovering over.");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!isHovering) return;

        if (TryGetScreenDirection(eventData, out Vector2 direction))
        {
            isDragging = true;
            previousDirection = direction;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isActivated || !isDragging) return;

        Debug.Log("Meow");

        if (TryGetScreenDirection(eventData, out Vector2 direction))
        {
            float deltaAngle = Vector2.SignedAngle(previousDirection, direction);
            currentTurnAngle = Mathf.Clamp(currentTurnAngle - deltaAngle, -maxTurnAngle, maxTurnAngle);
            Rotate();
            previousDirection = direction;
        }

        Debug.Log($"{name}: currentTurnAngle: {currentTurnAngle}");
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

    public void Activate() { isActivated = true; }
    public void Deactivate() { isActivated = false; }


}