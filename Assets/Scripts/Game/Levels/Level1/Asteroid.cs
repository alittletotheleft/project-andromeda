using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private VoidEvent _AsteroidHit;
    [SerializeField] private float moveSpeed = 20.0f;
    
    private void Update()
    {
        transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("AAAAA");
        if (other.CompareTag("ShipHitbox"))
        {
            _AsteroidHit.Invoke();
        }
    }

    private void DestroySelf()
    {
        // Play particles
        Destroy(gameObject);
    }
}