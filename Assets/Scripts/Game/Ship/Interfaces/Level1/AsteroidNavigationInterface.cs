using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class AsteroidNavigationInterface : MonoBehaviour
{
    [SerializeField] private Image ship;
    [SerializeField] private Vector2 shipPositionClamp = new(-50f, 50f);
    [Space]
    [SerializeField] private Image asteroid;
    [SerializeField] private Sprite asteroidReal;
    [SerializeField] private Sprite asteroidFake;
    [SerializeField] private Vector2 asteroidPositionClamp = new(-30f, 30f);
    [SerializeField] private float asteroidFakeChance = 0.5f;
    [Space]
    [SerializeField] private Slider vitalsBar;

    private void Awake()
    {
        vitalsBar.value = vitalsBar.maxValue;
    }

    public void OnShipMove(ShipEventOptions options)
    {
        Vector3 newPosition = ship.rectTransform.anchoredPosition;
        newPosition.x = Mathf.Lerp(shipPositionClamp.x, shipPositionClamp.y, (options.normalizedPosition.x+1f)/2f);
        Debug.Log($"{name}: {newPosition} ({options.normalizedPosition})");
        ship.rectTransform.anchoredPosition = newPosition;
    }

    public void OnAsteroidSpawn(AsteroidEventOptions options)
    {
        Vector3 newPosition = asteroid.rectTransform.anchoredPosition;
        if (Random.value < asteroidFakeChance)
        {
            asteroid.sprite = asteroidFake;
            newPosition.x = Mathf.Lerp(asteroidPositionClamp.y, asteroidPositionClamp.x, (options.normalizedPosition.x+1f)/2f);
        }
        else
        {
            asteroid.sprite = asteroidReal;
            newPosition.x = Mathf.Lerp(asteroidPositionClamp.x, asteroidPositionClamp.y, (options.normalizedPosition.x+1f)/2f);
        }
        asteroid.rectTransform.anchoredPosition = newPosition;
    }

    public void OnShipHit(ShipEventOptions options)
    {
        vitalsBar.value = options.normalizedHealth;
    }
}
