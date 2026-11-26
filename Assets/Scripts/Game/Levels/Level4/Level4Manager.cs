using UnityEngine;

public class Level4Manager : LevelManager
{
    [Space]
    [SerializeField] private GameObject testLevelInterfaceObject;

    public override void StartLevel()
    {
        _ShipScreens.oxygenScreen.Load(testLevelInterfaceObject);
    }

    public override void EndLevel() { }
}
