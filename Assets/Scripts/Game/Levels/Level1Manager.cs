using UnityEngine;

public class Level1Manager : LevelManager
{
    [Space]
    [SerializeField] private GameObject testLevelInterfaceObject;

    public override void StartLevel()
    {
        _ShipScreens.temperatureScreen.Load(testLevelInterfaceObject);
    }

    public override void EndLevel() { }
}
