using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ShipScreen : MonoBehaviour
{
    public void Clear()
    {
        int index;
        for (index = transform.childCount; index > 0; index--)
        {
            Destroy(transform.GetChild(index).gameObject);
        }
    }
    
    public void Load(GameObject newInterface)
    {
        Clear();

        Canvas interfaceCanvas = newInterface.GetComponent<Canvas>();
        Canvas screen = Instantiate(interfaceCanvas, transform, false);
        RectTransform screenTransform = screen.GetComponent<RectTransform>(); 
        screenTransform.localPosition = Vector3.zero;
    }

    public void Activate() { }
    public void Deactivate() { }
}
