using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class SteeringWheel : MonoBehaviour, IActivateable,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private float maxTurnAngle = 120.0f;
    [SerializeField] private float centerSpeed = 100.0f;
    private float currentTurnAngle;
    private bool isActivated;
    private bool isDragging;
    private Plane wheelPlane;
    private Vector3 previousDirection;

    private void Start()
    {
        currentTurnAngle = 0.0f;
        isActivated = false;
    }

    private void Update()
    {
        // transform.localRotation = Quaternion.AngleAxis(turnAngle, Vector3.forward);
        // if (!isActivated) return;

        if (!isDragging && !Mathf.Approximately(currentTurnAngle, 0f))
        {
            currentTurnAngle = Mathf.MoveTowards(currentTurnAngle, 0f, centerSpeed * Time.deltaTime);
            transform.localRotation = Quaternion.Euler(0f, 0f, currentTurnAngle);
        }
    }

    public float GetTurnAngle()
    {
        return currentTurnAngle;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log($"{name}: Some mouse button down.");

        if (eventData.button != PointerEventData.InputButton.Left) return;

        Debug.Log($"{name}: Left button down.");
        wheelPlane = new Plane(transform.forward, transform.position);
        if (TryGetPointOnWheelPlane(eventData, out Vector3 hitPoint))
        {
            isDragging = true;
            previousDirection = (hitPoint - transform.position).normalized;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Meow");

        if (!isActivated || !isDragging) return;

        Debug.Log("Woof");

        if (TryGetPointOnWheelPlane(eventData, out Vector3 hitPoint))
        {
            Vector3 currentDirection = (hitPoint - transform.position).normalized;
            if (currentDirection.magnitude > 0.0001f && previousDirection.magnitude > 0.0001f)
            {
                float deltaAngle = Vector3.SignedAngle(previousDirection, currentDirection, transform.forward);
                currentTurnAngle = Mathf.Clamp(currentTurnAngle + deltaAngle, -maxTurnAngle, maxTurnAngle);
                transform.localRotation = Quaternion.Euler(0f, 0f, currentTurnAngle);
            }
            previousDirection = currentDirection;
        }
        // Vector3 wheelPoint = mainCamera.WorldToScreenPoint(transform.position);
        // Vector2 direction = Mouse.current.position.ReadValue() - (Vector2)wheelPoint;
        // float mouseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        // float angleDelta = Mathf.DeltaAngle(previousMouseAngle, mouseAngle);
        // turnAngle = Mathf.Clamp(turnAngle - angleDelta, -maxTurnAngle, maxTurnAngle);
        // previousMouseAngle = currentMouseAngle;
        // Debug.Log($"{name} turnAngle: {turnAngle}");

        // Plane plane = new Plane(transform.forward, transform.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        Debug.Log($"{name}: Left button up.");
        isDragging = false;
    }

    private bool TryGetPointOnWheelPlane(PointerEventData eventData, out Vector3 hitPoint)
    {
        Camera rayCamera = eventData.pressEventCamera;
        if (rayCamera == null)
        {
            hitPoint = Vector3.zero;
            return false;
        }

        Ray ray = rayCamera.ScreenPointToRay(eventData.position);
        if (wheelPlane.Raycast(ray, out float enterDistance))
        {
            hitPoint = ray.GetPoint(enterDistance);
            return true;
        }

        hitPoint = Vector3.zero;
        return false;
    }

    public void Activate() { isActivated = true; }
    public void Deactivate() { isActivated = false; }


}