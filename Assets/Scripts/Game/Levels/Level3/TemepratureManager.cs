using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TemepratureManager : BaseRefreshScreen, IHealthDamageable
{
    [SerializeField] private TMP_Text temperatureText;
    [SerializeField] private TMP_Text directionText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Slider temperatureSlider;
    
    public float initialTemperature = 18f;
    public float temperatureDecay = 0.2f;
    
    private float temperature;
    private bool isPositiveDirection = true;
    

    public void StartScreen()
    {
        temperature = initialTemperature;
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
        
        // status
        statusText.text = (temperature < 0f) ? "FREEZING" : ((temperature > 35f) ? "OVERHEAT" : "NORMAL");
        statusText.color = (temperature < 0f) ? Color.cyan : ((temperature > 35f) ? Color.crimson : Color.chartreuse);
    }

    protected override IEnumerator CoroutineUpdate()
    {
        while (activateScreen)
        {
            yield return new WaitForSeconds(refreshSpeed);
            SetTemperature(temperature + temperatureDecay * (isPositiveDirection ? 1 : -1));
            RefreshDisplay();
        }
    }
    
    public bool IsDamaged()
    {
        if (temperature <= 0f) return true;
        return temperature >= 35f;
    }
    
    public bool IsDead()
    {
        if (temperature <= -25f) return true;
        return temperature >= 65f;
    }
}
