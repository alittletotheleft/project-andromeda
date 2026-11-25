using UnityEngine;

public class Level3Manager : LevelManager
{
    [Space]
    [SerializeField] private GameObject testLevelInterfaceObject;

    public override void StartLevel()
    {
        _ShipScreens.temperatureScreen.Load(testLevelInterfaceObject);
    }

    public override void EndLevel() { }
}
