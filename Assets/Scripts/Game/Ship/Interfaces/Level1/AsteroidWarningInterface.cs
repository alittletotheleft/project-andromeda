using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class AsteroidWarningInterface : MonoBehaviour
{
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private TMP_Text asteroidDistanceText;
    [SerializeField] private TMP_Text turnDirectionText;


    [Header("Text Properties")]
    [SerializeField] private float headerTextBlinkTime = 0.5f;
    [SerializeField] private float turnDirectionBlinkTime = 0.3f;

    private void OnEnable()
    {
        StartCoroutine(BlinkText(headerText, headerTextBlinkTime));
        StartCoroutine(BlinkText(turnDirectionText, turnDirectionBlinkTime));
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator BlinkText(TMP_Text text, float time)
    {
        float previousAlpha = text.alpha;
        while (true)
        {
            text.alpha = previousAlpha;
            yield return new WaitForSeconds(time);
            text.alpha = 0f;
            yield return new WaitForSeconds(time);
        }
    }

    public void OnAsteroidSpawn(AsteroidEventOptions options)
    {
        if (options.normalizedPosition.normalized.x < 0f)
            turnDirectionText.text = "TURN LEFT?";
        else
            turnDirectionText.text = "TURN RIGHT?";
    }

    public void OnAsteroidMove(AsteroidEventOptions options)
    {
        asteroidDistanceText.text = $"Asteroid detected in {options.position.z:0.0}m";
    }
}
