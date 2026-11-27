using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TemepratureManager : MonoBehaviour
{
    [SerializeField] private TMP_Text temperatureText;
    [SerializeField] private TMP_Text directionText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Slider temperatureSlider;
    
    
    public bool activateScreen = false;
    public float initialTemperature = 18f;
    public float refreshSize = 1f;
    public float refreshDelay = 1f;
    
    private float temperature;
    private bool isPositiveDirection = true;
    private Coroutine temperatureRoutine;
    

    void Start()
    {
        temperature = initialTemperature;
        RefreshDisplay();
        if (activateScreen) SetScreenActive(true);
    }
    
    public void SetScreenActive(bool isActive)
    {
        activateScreen = isActive;

        if (activateScreen && temperatureRoutine == null)
        {
            temperatureRoutine = StartCoroutine(MoveTemperature());
        }
        else if (!activateScreen && temperatureRoutine != null)
        {
            StopCoroutine(temperatureRoutine);
            temperatureRoutine = null;
        }
    }

    private void SetTemperature(float _temperature)
    {
        temperature = Mathf.Clamp(_temperature, temperatureSlider.minValue, temperatureSlider.maxValue);
    }

    private void RefreshDisplay()
    {
        temperatureSlider.value = temperature;
        temperatureText.text = temperature.ToString("F1");
        directionText.text = isPositiveDirection ? "Heating Mode" : "Cooling Mode";
        
        // status
        statusText.text = (temperature < 0f) ? "FREEZING" : ((temperature > 35f) ? "OVERHEAT" : "NORMAL");
        statusText.color = (temperature < 0f) ? Color.cyan : ((temperature > 35f) ? Color.crimson : Color.chartreuse);
    }

    IEnumerator MoveTemperature()
    {
        while (activateScreen)
        {
            yield return new WaitForSeconds(refreshDelay);
            SetTemperature(temperature + refreshSize * (isPositiveDirection ? 1 : -1));
            RefreshDisplay();
        }
    }

    public void ToggleDirection(bool state)
    {
        isPositiveDirection = state;
    }
    
}
