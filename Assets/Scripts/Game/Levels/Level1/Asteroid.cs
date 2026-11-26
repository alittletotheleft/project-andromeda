using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private ShipComponents _ShipComponents;
    [SerializeField] private VoidEvent _AsteroidHit;
    [SerializeField] private VoidEvent _AsteroidDodge;
    [SerializeField] private float moveSpeed = 20.0f;
    [SerializeField] private float maxXPosition = 20.0f;
    // private float tilt;
    private SteeringWheel steeringWheel;

    private void Awake()
    {
        steeringWheel = _ShipComponents.steeringWheel;
    }

    public void Initialize(float _moveSpeed)
    {
        moveSpeed = _moveSpeed;
    }
    
    private void Update()
    {
        // Vector3 movement = new (tilt, 0f, -1f);
        Vector3 movement = new (-steeringWheel.GetNormalizedTurnAngle(), 0f, -1f);
        transform.Translate(movement * moveSpeed * Time.deltaTime);
        
        Vector3 clamped = transform.position;
        clamped.x = Mathf.Clamp(clamped.x, -maxXPosition, maxXPosition);
        transform.position = clamped;

        if (transform.position.z < 0f)
        {
            _AsteroidDodge.Invoke();
            DestroySelf();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ShipHitbox"))
        {
            _AsteroidHit.Invoke();
            DestroySelf();
        }
    }

    private void DestroySelf()
    {
        // Play particles
        Destroy(gameObject);
    }
}