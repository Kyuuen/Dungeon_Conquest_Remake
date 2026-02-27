using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    public Text healthText;

    private float maxHealth;
    public void SetMaxHealth(float referenceHealth)
    {
        maxHealth = referenceHealth;
        slider.maxValue = maxHealth;
        slider.value = maxHealth;
        if(healthText != null )
            healthText.text = maxHealth.ToString() + "/" + maxHealth.ToString();
    }
    public void SetHealth(float health) 
    { 
        slider.value = health;
        if (healthText != null )
            healthText.text = health.ToString() + "/" + maxHealth.ToString();
    }
}
