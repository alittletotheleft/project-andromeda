using UnityEngine;

public class Level3Manager : LevelManager
{
    [Space]
    [SerializeField] private GameObject temperatureInterface;
    [SerializeField] private GameObject oxygenInterface;

    public override void StartLevel()
    {
        LoadMenuInterface();
        _ShipScreens.temperatureScreen.Load(temperatureInterface);
        _ShipScreens.oxygenScreen.Load(oxygenInterface);
    }

    public override void EndLevel() { }
}
