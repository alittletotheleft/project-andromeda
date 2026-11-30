
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimerManager : BaseRefreshScreen
{
    [SerializeField] private TMP_Text percentageDisplay;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text secondsDisplay;
    [SerializeField] private float timeStart = 120f; 
    
    private float timeRemaining = 100f;

    public void StartScreen()
    { 
        timeRemaining = timeStart;
        activateScreen = true;
        InitializeScreen();
    }
    
    private float ComputeTimePercentage()
    {
        return Mathf.Clamp((timeStart - timeRemaining) * 100 / timeStart, 0, 100);
    }
    
    protected override void RefreshDisplay()
    {
        var timePercentage = ComputeTimePercentage();
        percentageDisplay.text = timePercentage.ToString("F1") + "%";
        progressBar.value = timePercentage;
        secondsDisplay.text = "Estimated Time: " + Mathf.RoundToInt(timeRemaining) + "s";
    }

    protected override IEnumerator CoroutineUpdate()
    {
        while (activateScreen)
        {
            yield return new WaitForSeconds(refreshSpeed);
            timeRemaining = Mathf.Clamp(timeRemaining - refreshSpeed, 0, timeStart);
            RefreshDisplay();
        }
    }

    public bool IsTimeOver()
    {
        return !(timeRemaining > 0f);
    }
}
