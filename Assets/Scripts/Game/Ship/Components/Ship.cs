using Unity.VisualScripting;
using UnityEngine;

public class Ship : ShipComponent
{
    [SerializeField] private ShipEvent _ShipMove;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float maxXPosition = 10f;
    [SerializeField] private float maxTiltAngle = 10f;
    private Vector3 lastPosition;

    public override void Awake()
    {
        base.Awake();
        ResetPosition();
        lastPosition = transform.position;
    }

    public void OnSteeringWheelChanged(SteeringWheelEventOptions options)
    {
        if (!isActivated) return;

        transform.Translate(Vector3.right * options.normalizedTurn * moveSpeed * Time.deltaTime);
        Vector3 clamped = transform.position;
        clamped.x = Mathf.Clamp(clamped.x, -maxXPosition, maxXPosition);
        transform.position = clamped;

        // transform.eulerAngles = new Vector3(0, 0, options.normalizedTurn * maxTiltAngle);

        if (lastPosition != transform.position)
        {
            Vector3 normalizedPosition = transform.position;
            normalizedPosition.x = transform.position.x / maxXPosition;
            _ShipMove.Invoke(new ShipEventOptions
            {
                normalizedPosition = normalizedPosition
            });
        }

        lastPosition = transform.position;
    }

    public void ResetPosition()
    {
        transform.position = Vector3.zero;
    }
}
