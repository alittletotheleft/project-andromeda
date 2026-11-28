using UnityEngine;
using UnityEngine.UI;

public class AsteroidNavigationInterface : MonoBehaviour
{
    [SerializeField] private Image ship;
    [SerializeField] private Vector2 shipPositionClamp = new(-50f, 50f);
    [Space]
    [SerializeField] private Image asteroid;
    [SerializeField] private Vector2 asteroidPositionClamp = new(-30f, 30f);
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
        newPosition.x = Mathf.Lerp(asteroidPositionClamp.y, asteroidPositionClamp.x, (options.normalizedPosition.x+1f)/2f);
        asteroid.rectTransform.anchoredPosition = newPosition;
    }

    public void OnShipHit(ShipEventOptions options)
    {
        vitalsBar.value = options.normalizedHealth;
    }
}
