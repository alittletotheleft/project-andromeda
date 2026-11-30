using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TemepratureManager : BaseRefreshScreen, IHealthDamageable
{
    [SerializeField] private TMP_Text temperatureText;
    [SerializeField] private TMP_Text directionText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text integrityText;
    [SerializeField] private Slider temperatureSlider;
    [SerializeField] private float maxTimeOverflow = 25;
    [SerializeField] private Vector2 validThreshold =  new Vector2(0f, 35f);
    
    
    public float initialTemperature = 18f;
    public float temperatureDecay = 0.2f;
    
    private float temperature;
    private bool isPositiveDirection = true;
    private float deathCounter = 0;
    
    public void StartScreen()
    {
        temperature = initialTemperature;
        deathCounter = 0;
        isPositiveDirection = true; 
        activateScreen = true;      
        InitializeScreen();
    }

    private void SetTemperature(float _temperature)
    {
        temperature = Mathf.Clamp(_temperature, temperatureSlider.minValue, temperatureSlider.maxValue);
    }
    
    public void ToggleDirection(bool state)
    {
        isPositiveDirection = state;
    }

    protected override void RefreshDisplay()
    {
        temperatureSlider.value = temperature;
        temperatureText.text = temperature.ToString("F1");
        directionText.text = isPositiveDirection ? "Heating Mode" : "Cooling Mode";
        float integrityPercent = Mathf.Clamp01((maxTimeOverflow - deathCounter) / maxTimeOverflow) * 100f;
        integrityText.text = $"Integrity: {Mathf.RoundToInt(integrityPercent)}%";
        
        // status
        statusText.text = (temperature < validThreshold.x) ? ((temperature <= temperatureSlider.minValue)? "FREEZING" : "TOO COLD") : 
            ((temperature > validThreshold.y) ? ((temperature >= temperatureSlider.maxValue)? "OVERHEAT" : "TOO HOT") : 
                "NORMAL");
        statusText.color = (temperature < validThreshold.x) ? Color.cyan : 
            ((temperature > validThreshold.y) ? Color.crimson : 
                Color.chartreuse);
    }

    protected override IEnumerator CoroutineUpdate()
    {
        while (activateScreen)
        {
            yield return new WaitForSeconds(refreshSpeed);
            if (temperature <= temperatureSlider.minValue || temperature >= temperatureSlider.maxValue) deathCounter += refreshSpeed;
            SetTemperature(temperature + temperatureDecay * (isPositiveDirection ? 1 : -1));
            RefreshDisplay();
        }
    }
    
    public bool IsDamaged()
    {
        if (temperature < validThreshold.x) return true;
        return temperature > validThreshold.y;
    }
    
    public bool IsDead()
    {
        return (deathCounter > maxTimeOverflow);
    }
}
