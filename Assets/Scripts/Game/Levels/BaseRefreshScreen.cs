using System;
using System.Collections;
using UnityEngine;

public abstract class BaseRefreshScreen: MonoBehaviour
{
    [SerializeField] protected float refreshSpeed = 1f;
    [Space]
    
    public bool activateScreen = false;
    private Coroutine mainRoutine;
    
    protected void InitializeScreen()
    {
        RefreshDisplay();
        if (activateScreen) SetScreenActive(true);
    }
    
    private void SetScreenActive(bool isActive)
    {
        activateScreen = isActive;

        if (activateScreen && mainRoutine == null)
        {
            mainRoutine = StartCoroutine(CoroutineUpdate());
        }
        else if (!activateScreen && mainRoutine != null)
        {
            StopCoroutine(mainRoutine);
            mainRoutine = null;
        }
    }
    
    protected abstract void RefreshDisplay();
    protected abstract IEnumerator CoroutineUpdate();
}