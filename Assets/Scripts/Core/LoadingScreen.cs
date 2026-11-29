using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private Image indicator;
    [SerializeField] private float rotationSpeed;

    private void OnEnable()
    {
        StartCoroutine(Load());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator Load()
    {
        while (true)
        {
            indicator.rectTransform.Rotate(new Vector3(0, 0, -1) * rotationSpeed * Time.deltaTime);
            yield return null;
        }
    }
}
