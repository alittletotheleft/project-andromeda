using UnityEngine;

public class ShipManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private ShipScreens _ShipScreens;
    [SerializeField] private ShipComponents _ShipComponents;

    [Header("Ship Screens")]
    [SerializeField] private ShipScreen navigationScreen;
    [SerializeField] private ShipScreen fuelScreen;
    [SerializeField] private ShipScreen temperatureScreen;
    [SerializeField] private ShipScreen oxygenScreen;
    [SerializeField] private ShipScreen menuScreen;

    [Header("Ship Components")]
    [SerializeField] private Ship ship;
    [SerializeField] private SteeringWheel steeringWheel;

    public void InitializeShipData()
    {
        _ShipScreens.navigationScreen = navigationScreen;
        _ShipScreens.fuelScreen = fuelScreen;
        _ShipScreens.temperatureScreen = temperatureScreen;
        _ShipScreens.oxygenScreen = oxygenScreen;
        _ShipScreens.menuScreen = menuScreen;
        _ShipComponents.ship = ship;
        _ShipComponents.steeringWheel = steeringWheel;
    }

    public void ClearAllScreens()
    {
        _ShipScreens.navigationScreen.Clear();
        _ShipScreens.fuelScreen.Clear();
        _ShipScreens.temperatureScreen.Clear();
        _ShipScreens.oxygenScreen.Clear();
        _ShipScreens.menuScreen.Clear();
    }
}
