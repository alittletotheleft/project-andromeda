using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ShipScreen : MonoBehaviour
{
    public void Clear()
    {
        int index;
        for (index = transform.childCount; index >= 0; index--)
        {
            Destroy(transform.GetChild(index).gameObject);
        }
    }
    
    public void Load(Canvas newScreen)
    {
        Clear();

        Instantiate(newScreen, transform, false);   
    }

    public void Activate() { }
    public void Deactivate() { }
}
