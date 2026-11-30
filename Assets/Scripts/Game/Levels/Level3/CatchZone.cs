
using UnityEngine;

public class CatchZone : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 15f;    
    [SerializeField] private float gravity = 12f;      
    [SerializeField] private float maxVelocity = 10f;   
    [Tooltip("The more the bouncier")]
    [SerializeField] private float bounceFactor = 0.3f; 

    [Header("Boundaries")]
    [SerializeField] private RectTransform oxygenBox;
    
    [Header("Target")]
    [SerializeField] private RectTransform target;
    public bool IsTargetInside { get; private set; } // for checking if target us caught

    private RectTransform catchZoneRect;
    private float currentVelocity;
    private bool isJumping;

    void Awake()
    {
        catchZoneRect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        // pixels per second^2 adjustment
        moveSpeed *= 100;
        gravity *= 100;
        maxVelocity *= 100;
    }

    void Update()
    {
        // apply either jump/move speed or gravity 
        currentVelocity += ((isJumping) ? moveSpeed : gravity * -1) * Time.deltaTime;
        MoveAndClamp();
        CheckTargetOverlap();
    }
    
    public void StartJump()
    {
        isJumping = true;
    }
    
    public void StopJump()
    {
        isJumping = false;
    }

    // physically move the thing
    private void MoveAndClamp()
    {
        currentVelocity = Mathf.Clamp(currentVelocity, -maxVelocity, maxVelocity);

        Vector2 anchoredPos = catchZoneRect.anchoredPosition;
        anchoredPos.y += currentVelocity * Time.deltaTime;

        float boxHalfHeight = oxygenBox.rect.height * 0.5f;
        float reelHalfHeight = catchZoneRect.rect.height * 0.5f;

        float minY = -boxHalfHeight + reelHalfHeight;
        float maxY = boxHalfHeight - reelHalfHeight;

        if (anchoredPos.y <= minY)
        {
            anchoredPos.y = minY;
            if (currentVelocity < 0)
                currentVelocity = -currentVelocity * bounceFactor;
        }
        else if (anchoredPos.y >= maxY)
        {
            anchoredPos.y = maxY;
            if (currentVelocity > 0)
                currentVelocity = 0f;
        }

        catchZoneRect.anchoredPosition = anchoredPos;
    }
    
    private void CheckTargetOverlap()
    {
        if (target == null)
        {
            IsTargetInside = false;
            return;
        }
        
        float zoneHalf = catchZoneRect.rect.height * 0.5f;
        float zoneMinY = catchZoneRect.anchoredPosition.y - zoneHalf;
        float zoneMaxY = catchZoneRect.anchoredPosition.y + zoneHalf;

        float targetCenterY = target.anchoredPosition.y;
        IsTargetInside = targetCenterY >= zoneMinY && targetCenterY <= zoneMaxY;
    }
    
    public void ResetZone()
    {
        isJumping = false;
        currentVelocity = 0f;
    }
}