using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingInterface : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private float rotateSpeed = 100f;

    private void OnEnable()
    {
        StartCoroutine(Rotate());
    }

    private void OnDisable()
    {
        StopAllCoroutines();    
    }

    private IEnumerator Rotate()
    {
        while (true)
        {
            image.rectTransform.Rotate(new Vector3(0f, 0f, -1f) * rotateSpeed * Time.deltaTime);
            yield return null;
        }
    }
}
