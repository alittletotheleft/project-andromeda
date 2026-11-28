using UnityEngine;

public class Level2Manager : LevelManager
{
    [Space]
    [SerializeField] private GameObject testLevelInterfaceObject;
    [SerializeField] private GameObject topLeftScreenInterface;
    [SerializeField] private GameObject topRightScreenInterface;
    [SerializeField] private GameObject leftScreenInterface;

    public override void StartLevel()
    {
        LoadMenuInterface();
        
        _ShipScreens.oxygenScreen.Load(testLevelInterfaceObject);
        _ShipScreens.fuelScreen.Load(topLeftScreenInterface);
        _ShipScreens.navigationScreen.Load(topRightScreenInterface);
        _ShipScreens.temperatureScreen.Load(leftScreenInterface);
    }

    public override void EndLevel() { }
}
