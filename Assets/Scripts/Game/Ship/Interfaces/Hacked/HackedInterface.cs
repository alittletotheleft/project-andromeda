using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HackedInterface : MonoBehaviour
{
    [SerializeField] private Image hackedImage;
    [SerializeField] private Sprite[] hackedSprites;
    [SerializeField] private Vector2 hackTimeVariance = new(0.25f,0.5f);

    private void OnEnable()
    {
        StartCoroutine(RapidHack());
    }

    private void OnDisable()
    {
        StopAllCoroutines();    
    }

    private IEnumerator RapidHack()
    {
        while (true)
        {
            int index = Random.Range(0, hackedSprites.Length); 
            hackedImage.sprite = hackedSprites[index];
            float time = Random.Range(hackTimeVariance.x, hackTimeVariance.y);
            yield return new WaitForSeconds(time);
        }
    }
}
