using Unity.VisualScripting;
using UnityEngine;

public class Ship : ShipComponent
{   
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float maxXPosition = 10f;
    
    public override void Awake()
    {
        base.Awake();
        ResetPosition();
    }

    public void OnSteeringWheelChanged(SteeringWheelOptions options)
    {
        if (!isActivated) return;
        Debug.Log("Meow");
        transform.Translate(Vector3.right * options.normalizedTurn * moveSpeed * Time.deltaTime);
        Vector3 clamped = transform.position;
        clamped.x = Mathf.Clamp(clamped.x, -maxXPosition, maxXPosition);
        transform.position = clamped;
    }

    public void ResetPosition()
    {
        transform.position = Vector3.zero;
    }
}
