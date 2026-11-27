using System.Collections;
using TMPro;
using UnityEngine;

public class OxygenManager : MonoBehaviour
{
    [SerializeField] private TMP_Text oxygenText;
    [SerializeField] private float oxygenDecay = 1f;
    [SerializeField] private float decaySpeed = 1f;

    public bool activateScreen = false;
    private float oxygen = 100;
    private float initialOxygenLevel = 100;
    private Coroutine oxygenRoutine;
    
    void Start()
    {
        oxygen = initialOxygenLevel;
        RefreshDisplay();
        if (activateScreen) SetScreenActive(true);
    }
    
    private void SetOxygen(float _oxygen)
    {
        oxygen = Mathf.Clamp(_oxygen, 0, 100);
    }
    
    public void SetScreenActive(bool isActive)
    {
        activateScreen = isActive;

        if (activateScreen && oxygenRoutine == null)
        {
            oxygenRoutine = StartCoroutine(MoveOxygen());
        }
        else if (!activateScreen && oxygenRoutine != null)
        {
            StopCoroutine(oxygenRoutine);
            oxygenRoutine = null;
        }
    }

    private void RefreshDisplay()
    {
        oxygenText.text = oxygen.ToString("F2") + "%";
    }

    IEnumerator MoveOxygen()
    {
        while (activateScreen)
        {
            yield return new WaitForSeconds(decaySpeed);
            SetOxygen(oxygen - oxygenDecay);
            RefreshDisplay();
        }
    }
}