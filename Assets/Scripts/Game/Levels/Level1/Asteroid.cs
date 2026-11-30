using UnityEngine;
using Random = UnityEngine.Random;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private AsteroidEvent _AsteroidMove;
    [SerializeField] private VoidEvent _AsteroidHit;
    [SerializeField] private VoidEvent _AsteroidDodge;
    [SerializeField] private GameObject explosionParticles;
    
    [Header("Audio")] 
    [SerializeField] private SoundEffectEvent _SoundEffectPlay;
    [SerializeField] private SoundEffectData asteroidHit;
    [SerializeField] private SoundEffectData asteroidWhizz;
    private float moveSpeed = 0f;

    public void Initialize(Vector3 _position, float _moveSpeed)
    {
        transform.position = _position;
        moveSpeed = _moveSpeed;
    }

    private void Update()
    {
        transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);
        _AsteroidMove.Invoke(new AsteroidEventOptions { position = transform.position });

        if (transform.position.z < 0f)
        {
            _AsteroidDodge.Invoke();
            _SoundEffectPlay.Invoke(new SoundEffectEventOptions {
                data = asteroidWhizz, position = transform.position
            });
            DestroySelf();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ShipHitbox"))
        {
            _AsteroidHit.Invoke();
            _SoundEffectPlay.Invoke(new SoundEffectEventOptions {
                data = asteroidHit, position = transform.position
            });
            DestroySelf();
        }
    }

    private void DestroySelf()
    {
        GameObject particles = Instantiate(explosionParticles);
        particles.transform.position = transform.position;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}