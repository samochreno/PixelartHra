using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    public void SetHealth(int maxHealth, int health)
    {
        slider.maxValue = maxHealth;
        slider.value = health;
    }
}
