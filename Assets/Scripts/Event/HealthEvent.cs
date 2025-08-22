using System;
using UnityEngine;

public class HealthEvent
{
    public Action<int, int> OnUpdateHealth;
    public void UpdateHealth(int maxHealth, int curentHealth)
    {
        OnUpdateHealth.Invoke(maxHealth, curentHealth);
    }
}
