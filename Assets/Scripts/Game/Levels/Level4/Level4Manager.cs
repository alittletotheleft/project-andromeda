using System.Collections.Generic;
using UnityEngine;

public class Level4Manager : LevelManager
{
    [SerializeField] private GameObject p1InitialUpload;
    
    private P1InitialUpload _p1InitialUpload;
    
    public override void StartLevel()
    {
        LoadMenuInterface();
        LoadScreens();
        FetchComponents();
        StartScreens();
    }

    public override void EndLevel()
    {

    }

    public void LoadScreens()
    {
        _ShipScreens.navigationScreen.Load(p1InitialUpload);
    }

    public void FetchComponents()
    {
        
    }

    public void StartScreens()
    {
        _p1InitialUpload = _ShipScreens.navigationScreen.GetComponentInChildren<P1InitialUpload>();
    }
}