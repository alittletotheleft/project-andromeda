using System.Collections;
using TMPro;
using UnityEngine;

public class OxygenManager : BaseRefreshScreen, IHealthDamageable
{
    [SerializeField] private TMP_Text oxygenText;
    [SerializeField] private float oxygenDecay = 0.04f;
    
    [Header("Catching")]
    [SerializeField] private CatchZone catchZone;
    [SerializeField] private float timerWhenCatched = 0f;
    
    private float oxygen = 100;
    private float initialOxygenLevel = 100;
    
    public void StartScreen()
    {
        oxygen = initialOxygenLevel;
        InitializeScreen();
    }
    
    private void SetOxygen(float _oxygen)
    {
        oxygen = Mathf.Clamp(_oxygen, 0, 100);
    }

    protected override void RefreshDisplay()
    {
        oxygenText.text = oxygen.ToString("F2") + "%";
    }

    protected override IEnumerator CoroutineUpdate()
    {
        while (activateScreen)
        {
            yield return new WaitForSeconds(refreshSpeed);
            SetOxygen(oxygen - oxygenDecay * ((catchZone.IsTargetInside) ? timerWhenCatched : 1f));
            RefreshDisplay();
        }
    }
    
    public bool IsDamaged()
    {
        return !(catchZone.IsTargetInside);
    }
    
    public bool IsDead()
    {
        return oxygen <= 0f;
    }
}