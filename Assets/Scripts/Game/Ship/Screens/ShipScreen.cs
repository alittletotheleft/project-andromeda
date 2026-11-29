using UnityEngine;

public class ShipScreen : MonoBehaviour
{
    [SerializeField] private ShipScreenSlot slot;
    private ShipInterface currentInterface = null;
    
    public void Awake()
    {
        slot.Initialize(this);
    }

    public ShipInterface GetInterface()
    {
        return currentInterface;
    }

    public void Clear()
    {
        if (transform.childCount == 0) return;
        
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
        if (newInterface == null) return null;
        
        Clear();

        Canvas interfaceCanvas = newInterface.GetComponent<Canvas>();
        Canvas screen = Instantiate(interfaceCanvas, transform, false);
        RectTransform screenTransform = screen.GetComponent<RectTransform>(); 
        screenTransform.localPosition = Vector3.zero;

        currentInterface = screen.GetComponent<ShipInterface>();
        return currentInterface;
    }
}
