using UnityEngine;

[CreateAssetMenu(fileName = "Ship Screens", menuName = "ScriptableObjects/Data/Ship Screens")]
public class ShipScreens : ScriptableObject
{
    public ShipScreen navigationScreen;
    public ShipScreen fuelScreen;
    public ShipScreen temperatureScreen;
    public ShipScreen oxygenScreen;
    public ShipScreen menuScreen;
}
