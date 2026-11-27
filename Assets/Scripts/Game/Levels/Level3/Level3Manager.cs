using UnityEngine;

public class Level3Manager : LevelManager
{
    [Space]
    [SerializeField] private GameObject temperatureInterface;
    [SerializeField] private GameObject oxygenInterface;
    [SerializeField] private GameObject healthInterface;
    [SerializeField] private GameObject timerInterface;

    public override void StartLevel()
    {
        LoadMenuInterface();
        _ShipScreens.temperatureScreen.Load(temperatureInterface);
        _ShipScreens.oxygenScreen.Load(oxygenInterface);
        _ShipScreens.fuelScreen.Load(healthInterface);
        _ShipScreens.navigationScreen.Load(timerInterface);
    }

    public override void EndLevel() { }
}
