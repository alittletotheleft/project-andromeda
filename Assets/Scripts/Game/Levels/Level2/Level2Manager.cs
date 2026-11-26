using UnityEngine;

public class Level2Manager : LevelManager
{
    [Space]
    [SerializeField] private GameObject testLevelInterfaceObject;
    [SerializeField] private GameObject topLeftScreenInterface;
    [SerializeField] private GameObject topRightScreenInterface;

    public override void StartLevel()
    {
        _ShipScreens.oxygenScreen.Load(testLevelInterfaceObject);
        _ShipScreens.fuelScreen.Load(topLeftScreenInterface);
        _ShipScreens.navigationScreen.Load(topRightScreenInterface);
    }

    public override void EndLevel() { }
}
