using UnityEngine;

public class TestLevelManager : LevelManager
{
    // TODO: Loading interface should return the Interface object that was loaded
    [SerializeField] private GameObject testInterface;

    public override void StartLevel()
    {
        _ShipScreens.temperatureScreen.Load(testInterface);
    }

    public override void EndLevel()
    {

    }
}
