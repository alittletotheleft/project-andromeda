using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WarningInterface : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private float blinkAppearTime = 1f;
    [SerializeField] private float blinkDisappearTime = 0.5f;

    private void OnEnable()
    {
        StartCoroutine(Blink());
    }

    private void OnDisable()
    {
        StopAllCoroutines();    
    }

    private IEnumerator Blink()
    {
        while (true)
        {
            image.gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkAppearTime);
            image.gameObject.SetActive(false);
            yield return new WaitForSeconds(blinkDisappearTime);
        }
    }
}
