using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Tooltip("Degree offsets from the camera's starting rotation, ordered left to right. 0 = starting pose.")]
    [SerializeField] private float[] angleOffsets = { -70f, 0f, 70f, 180f };
    // [SerializeField] private float maxTiltAngle = 3f;

    [Header("Turn Feel")]
    [SerializeField] private float turnDuration = 0.4f;
    [Tooltip("Higher values overshoot further before settling.")]
    [SerializeField] private float overshoot = 1.1f;
    [Tooltip("Enable if left and right inputs turn in the opposite direction.")]
    [SerializeField] private bool invertDirection;

    private int currentIndex;
    private float currentOffset;
    private Quaternion baseRotation;
    private Tween turnTween;

    private void Start()
    {
        if (angleOffsets == null || angleOffsets.Length == 0)
            return;

        // Whatever rotation the camera has in the Inspector is treated as 0 degrees (center)
        baseRotation = transform.localRotation;
        currentIndex = GetCenterIndex();
        SetOffset(angleOffsets[currentIndex]);
    }

    private int GetCenterIndex()
    {
        int closest = 0;

        for (int i = 1; i < angleOffsets.Length; i++)
        {
            if (Mathf.Abs(Mathf.DeltaAngle(0f, angleOffsets[i])) < Mathf.Abs(Mathf.DeltaAngle(0f, angleOffsets[closest])))
                closest = i;
        }

        return closest;
    }

    private void OnDestroy()
    {
        turnTween?.Kill();
    }

    public void Look(InputAction.CallbackContext context)
    {
        if (!context.started)
            return;

        float input = context.ReadValue<float>();
        if (Mathf.Approximately(input, 0f))
            return;

        int direction = input > 0f ? 1 : -1;
        if (invertDirection)
            direction = -direction;

        Turn(direction);
    }

    private void Turn(int direction)
    {
        if (angleOffsets == null || angleOffsets.Length == 0)
            return;

        // Normalize currentOffset to [-180, 180] so repeated full rotations never drift
        currentOffset = Mathf.DeltaAngle(0f, currentOffset);

        int nextIndex = (currentIndex + direction + angleOffsets.Length) % angleOffsets.Length;

        float delta = direction > 0
            ? Mathf.Repeat(angleOffsets[nextIndex] - currentOffset, 360f)
            : -Mathf.Repeat(currentOffset - angleOffsets[nextIndex], 360f);

        currentIndex = nextIndex;
        float targetOffset = currentOffset + delta;

        turnTween?.Kill();
        turnTween = DOTween
            .To(() => currentOffset, SetOffset, targetOffset, turnDuration)
            .SetEase(Ease.OutBack, overshoot);
    }

    private void SetOffset(float offset)
    {
        currentOffset = offset;
        transform.localRotation = Quaternion.AngleAxis(offset, Vector3.up) * baseRotation;
    }

    public void OnSteeringWheelChanged(SteeringWheelEventOptions options)
    {
        // Camera.main.transform.eulerAngles = new(0f, 0f, options.normalizedTurn * maxTiltAngle);
    }
}