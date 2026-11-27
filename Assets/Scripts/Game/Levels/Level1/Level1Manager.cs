using UnityEngine;

public class Level1Manager : LevelManager
{
    [Header("Interfaces")]
    [SerializeField] private GameObject hackedInterface;
    [SerializeField] private GameObject asteroidNavigationInterface;
    [SerializeField] private GameObject shipFuelInterface;
    private SteeringWheel steeringWheel;

    public override void StartLevel()
    {
        LoadMenuInterface();
        
        _ShipScreens.navigationScreen.Load(asteroidNavigationInterface);
        _ShipScreens.fuelScreen.Load(shipFuelInterface);
        steeringWheel = _ShipComponents.steeringWheel;
        steeringWheel.Activate();
    }

    public override void EndLevel()
    {
        if (!_GameState.isGameRunning) return;
    }
}
