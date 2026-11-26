using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ShipScreen : MonoBehaviour
{
    private ShipInterface currentInterface = null;
    
    public ShipInterface GetInterface()
    {
        return currentInterface;
    }

    public void Clear()
    {
        if (transform.childCount == 0) return;
        // Debug.Log($"{name}: {transform.childCount}");
        
        int index;
        for (index = transform.childCount; index > 0; index--)
        {
            Destroy(transform.GetChild(index-1).gameObject);
        }
    }
    
    public ShipInterface Load(GameObject newInterface)
    {
        Clear();

        Canvas interfaceCanvas = newInterface.GetComponent<Canvas>();
        Canvas screen = Instantiate(interfaceCanvas, transform, false);
        RectTransform screenTransform = screen.GetComponent<RectTransform>(); 
        screenTransform.localPosition = Vector3.zero;

        currentInterface = screen.GetComponent<ShipInterface>();
        return currentInterface;
    }

    public void Activate() { }
    public void Deactivate() { }
}
