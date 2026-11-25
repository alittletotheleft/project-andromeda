using UnityEngine;

public class TestLevelManager : LevelManager
{
    [Space]
    [SerializeField] private GameObject testInterfaceObject;

    public override void StartLevel()
    {
        _ShipScreens.temperatureScreen.Load(testInterfaceObject);
    }

    public override void EndLevel()
    {
        
    }
}
