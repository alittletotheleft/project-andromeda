using UnityEngine;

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
            GameObject child = transform.GetChild(index - 1).gameObject;
            child.SetActive(false);
            Destroy(child);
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
}
