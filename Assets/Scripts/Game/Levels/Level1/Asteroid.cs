using UnityEngine;
using Random = UnityEngine.Random;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private ShipComponents _ShipComponents;
    [SerializeField] private VoidEvent _AsteroidHit;
    [SerializeField] private VoidEvent _AsteroidDodge;
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float maxXPosition = 5f;
    [SerializeField] private float playerGap = 10f;
    // private float tilt;
    private SteeringWheel steeringWheel;
    private Vector3 startingPosition;

    private void Awake()
    {
        steeringWheel = _ShipComponents.steeringWheel;
    }

    private void Start()
    {
        startingPosition = transform.position;
        // if (Random.Range(0, 2) == 0)
        // {
        //     startingPosition = transform.position;
        //     startingPosition.x +=
        // }
        // else
        // {
        //     startingPosition = transform.position;
        // }
    }

    public void Initialize(float _moveSpeed)
    {
        moveSpeed = _moveSpeed;
    }

    // This is really stupid
    private void Update()
    {
        // Vector3 movement = new (tilt, 0f, -1f);
        // Vector3 movement = new(-steeringWheel.GetNormalizedTurnAngle(), 0f, -1f);
        Vector3 movement = Vector3.back;
        transform.Translate(movement * moveSpeed * Time.deltaTime);

        // Vector3 clamped = transform.position;
        // clamped.x = Mathf.Clamp(clamped.x, -maxXPosition, maxXPosition);
        // if (startingPosition.x < 0)
        //     clamped.x = Mathf.Clamp(clamped.x, startingPosition.x, playerGap);
        // else
        //     clamped.x = Mathf.Clamp(clamped.x, -playerGap, startingPosition.x);
        // transform.position = clamped;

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
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}