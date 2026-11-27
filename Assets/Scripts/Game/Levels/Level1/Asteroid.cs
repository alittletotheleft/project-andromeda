using UnityEngine;
using Random = UnityEngine.Random;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private VoidEvent _AsteroidHit;
    [SerializeField] private VoidEvent _AsteroidDodge;
    private float moveSpeed = 0f;

    public void Initialize(Vector3 _position, float _moveSpeed)
    {
        transform.position = _position;
        moveSpeed = _moveSpeed;
    }

    // This is really stupid
    private void Update()
    {
        transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);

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