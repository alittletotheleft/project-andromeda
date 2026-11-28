using UnityEngine;
using UnityEngine.UI;

public class L3HealthManager : MonoBehaviour
{
    [SerializeField] Slider healthSlider;
    [SerializeField] float maxHealth = 100f;
    private float currentHealth;

    public void StartScreen()
    {
        ResetHealth();
    }
    
    public void DecreaseHealth(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        RefreshDisplay();
    }

    private void ResetHealth()
    {
        currentHealth = maxHealth;
        RefreshDisplay();
    }

    public bool IsHealthGone()
    {
        return currentHealth == 0;
    }

    private void RefreshDisplay()
    {
        healthSlider.value = currentHealth;
    }
}
