using UnityEngine;

public class OxygenBall : MonoBehaviour
{
    private enum BallState
    {
        MovingToTarget,
        HoveringInArea,
        Pausing
    }

    [Header("Boundaries")]
    [Tooltip("The parent/container RectTransform representing the oxygen bar bounds.")]
    [SerializeField] private RectTransform oxygenBar;

    [Header("Movement Settings")]
    [SerializeField] private float minSpeed = 80f;
    [SerializeField] private float maxSpeed = 350f;
    [Tooltip("How smoothly the ball reaches its speed (lower = sharper/twitchier, higher = sluggish).")]
    [SerializeField] private float smoothTime = 0.25f;

    [Header("Behavior Durations")]
    [SerializeField] private Vector2 pauseDurationRange = new Vector2(0.3f, 1.2f);
    [SerializeField] private Vector2 hoverDurationRange = new Vector2(1.0f, 2.5f);
    
    [Header("Hover / Area Wander Settings")]
    [Tooltip("How far the ball wobbles around its local anchor during hover state.")]
    [SerializeField] private float hoverRadius = 30f;
    [Tooltip("Frequency of the wobble during hovering.")]
    [SerializeField] private float hoverFrequency = 3f;

    [Header("Behavior Chances (Weights)")]
    [Range(0f, 1f)] [SerializeField] private float chanceToDart = 0.25f; // Chance for rapid fast movement
    [Range(0f, 1f)] [SerializeField] private float chanceToHover = 0.40f;

    // Component References & State
    private RectTransform ballRect;
    private BallState currentState;
    private float stateTimer;

    // Movement tracking
    private float currentVelocityY;
    private float targetY;
    private float hoverCenterY;
    private float currentSpeed;

    private void Awake()
    {
        ballRect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        // Default target to starting position
        targetY = ballRect.anchoredPosition.y;
        PickNewAction();
    }

    private void Update()
    {
        GetBounds(out float minY, out float maxY);

        stateTimer -= Time.deltaTime;

        switch (currentState)
        {
            case BallState.MovingToTarget:
                MoveTowardsTarget(targetY);
                if (Mathf.Abs(ballRect.anchoredPosition.y - targetY) < 2f || stateTimer <= 0f)
                {
                    PickNewAction();
                }
                break;

            case BallState.HoveringInArea:
                // Oscillate gently with slight noise around the hover anchor
                float wobble = Mathf.Sin(Time.time * hoverFrequency) * hoverRadius;
                float hoverTarget = Mathf.Clamp(hoverCenterY + wobble, minY, maxY);
                MoveTowardsTarget(hoverTarget);

                if (stateTimer <= 0f)
                {
                    PickNewAction();
                }
                break;

            case BallState.Pausing:
                // Decelerate to 0 velocity smoothly
                MoveTowardsTarget(ballRect.anchoredPosition.y);

                if (stateTimer <= 0f)
                {
                    PickNewAction();
                }
                break;
        }

        ClampPosition(minY, maxY);
    }
    
    private void MoveTowardsTarget(float desiredY)
    {
        Vector2 pos = ballRect.anchoredPosition;
        pos.y = Mathf.SmoothDamp(pos.y, desiredY, ref currentVelocityY, smoothTime, currentSpeed);
        ballRect.anchoredPosition = pos;
    }
    
    private void PickNewAction()
    {
        GetBounds(out float minY, out float maxY);
        float roll = Random.value;

        if (currentState != BallState.Pausing && roll < 0.25f)
        {
            // Enter Pause state
            currentState = BallState.Pausing;
            stateTimer = Random.Range(pauseDurationRange.x, pauseDurationRange.y);
            currentSpeed = minSpeed;
        }
        else if (roll < (0.25f + chanceToHover))
        {
            // Enter Hover/Area state
            currentState = BallState.HoveringInArea;
            hoverCenterY = ballRect.anchoredPosition.y;
            stateTimer = Random.Range(hoverDurationRange.x, hoverDurationRange.y);
            currentSpeed = minSpeed * 1.2f;
        }
        else
        {
            // Move to a new random point within the bar
            currentState = BallState.MovingToTarget;
            targetY = Random.Range(minY, maxY);

            // Determine if this is a sudden fast dart or normal pace
            bool isDarting = Random.value < chanceToDart;
            currentSpeed = isDarting ? maxSpeed : Random.Range(minSpeed, maxSpeed * 0.65f);
            stateTimer = Random.Range(1.0f, 3.0f);
        }
    }
    
    private void GetBounds(out float minY, out float maxY)
    {
        if (oxygenBar == null)
        {
            minY = -100f;
            maxY = 100f;
            return;
        }

        float barHalfHeight = oxygenBar.rect.height * 0.5f;
        float ballHalfHeight = ballRect.rect.height * 0.5f;

        minY = -barHalfHeight + ballHalfHeight;
        maxY = barHalfHeight - ballHalfHeight;
    }
    
    private void ClampPosition(float minY, float maxY)
    {
        Vector2 pos = ballRect.anchoredPosition;
        if (pos.y < minY)
        {
            pos.y = minY;
            currentVelocityY = 0f;
        }
        else if (pos.y > maxY)
        {
            pos.y = maxY;
            currentVelocityY = 0f;
        }
        ballRect.anchoredPosition = pos;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (minSpeed < 0) minSpeed = 0;
        if (maxSpeed < minSpeed) maxSpeed = minSpeed;
    }
#endif
}