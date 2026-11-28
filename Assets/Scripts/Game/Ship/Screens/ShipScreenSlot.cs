using UnityEngine;

[CreateAssetMenu(fileName = "New Ship Screen Slot", menuName = "ScriptableObjects/Data/Ship Screen Slot")]
public class ShipScreenSlot : ScriptableObject
{
    private ShipScreen screen;

    public void Initialize(ShipScreen newScreen)
    {
        screen = newScreen;
    }

    public void Load(GameObject shipInterface)
    {
        if (screen != null)
            screen.Load(shipInterface);
    }
}
