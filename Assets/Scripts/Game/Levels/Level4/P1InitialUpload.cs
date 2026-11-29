using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class P1InitialUpload : MonoBehaviour
{
    [SerializeField] private GameObject uploadDisplay;
    [SerializeField] private GameObject loadingDisplay;
    [SerializeField] private GameObject confirmDisplay;
    [SerializeField] private Slider uploadSlider;
    [SerializeField] private TMP_Text uploadText;
    [SerializeField] private float uploadTime = 30f;
    private float progress = 0;
    
    // Events
    public event Action OnNextPhase;

    public void StartScreen()
    {
        progress = 0;
        uploadSlider.value = 100;
        UpdateDisplay();
        uploadDisplay.SetActive(true);
        loadingDisplay.SetActive(false);
        confirmDisplay.SetActive(false);
    }
    
    public void RunLoading()
    {
        uploadDisplay.SetActive(false);
        loadingDisplay.SetActive(true);
        StartCoroutine(Upload());
    }

    public void ConfirmScan(bool confirm)
    {
        if (!confirm)
        {
            StartScreen();
        }
        else
        {
            OnNextPhase?.Invoke();
        }
    }

    private void UpdateDisplay()
    {
        uploadSlider.value = progress;
        uploadText.text = Mathf.RoundToInt(progress).ToString() + "%";
    }

    IEnumerator Upload()
    {
        while (progress < 100)
        {
            UpdateDisplay();
            yield return new WaitForSeconds(0.2f);
            progress = Mathf.Clamp(progress + uploadSlider.maxValue / (uploadTime / 0.2f), 0, 100); 
        }
        UpdateDisplay();
        yield return new WaitForSeconds(1f);
        loadingDisplay.SetActive(false);
        confirmDisplay.SetActive(true);
    }
}
