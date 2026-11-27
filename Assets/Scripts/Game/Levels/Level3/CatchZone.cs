using System;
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
        if (isJumping)
        {
            currentVelocity += moveSpeed * Time.deltaTime;
        }
        else
        {
            ApplyGravity();
        }

        MoveAndClamp();
    }
    
    public void StartJump()
    {
        isJumping = true;
    }
    
    public void StopJump()
    {
        isJumping = false;
    }

    private void ApplyGravity()
    {
        currentVelocity -= gravity * Time.deltaTime;
    }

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
}