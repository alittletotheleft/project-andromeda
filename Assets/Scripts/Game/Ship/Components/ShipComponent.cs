using UnityEngine;

public class ShipComponent : MonoBehaviour
{
    protected bool isActivated;
    
    public virtual void Awake()
    {
        isActivated = false;
    } 

    public void Activate() { isActivated = true; }
    public void Deactivate() { isActivated = false; }
}
