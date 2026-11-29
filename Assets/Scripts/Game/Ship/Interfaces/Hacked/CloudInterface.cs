using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CloudInterface : MonoBehaviour
{
    [SerializeField] private Image cloudImage;
    [SerializeField] private Sprite[] cloudSprites;
    [SerializeField] private float cloudBlink = 1f;
    private int index;

    private void OnEnable()
    {
        index = 0;
        StartCoroutine(RapidFlash());
    }

    private void OnDisable()
    {
        StopAllCoroutines();    
    }

    private IEnumerator RapidFlash()
    {
        while (true)
        {
            cloudImage.sprite = cloudSprites[index];
            yield return new WaitForSeconds(cloudBlink);
            index++;
            if (index >= cloudSprites.Length)
                index = 0;
        }
    }
}
