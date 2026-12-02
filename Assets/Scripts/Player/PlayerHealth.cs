using System;
using UnityEngine;

public class PlayerHealth : AbstractHealth
{
    public event Action<float, float> HealthChanged;

    private void Start()
    {
        HealthChanged?.Invoke(Health, MaximumHealth);
    }

    internal override void TakeDamage(float damage)
    {
        float previousHealth = Health;
        base.TakeDamage(damage);

        if (!Mathf.Approximately(previousHealth, Health))
            HealthChanged?.Invoke(Health, MaximumHealth);
    }

    public override void ResetHealth()
    {
        base.ResetHealth();
        HealthChanged?.Invoke(Health, MaximumHealth);
    }
}