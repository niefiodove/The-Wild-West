using System;
using UnityEngine;

public abstract class AbstractHealth : MonoBehaviour
{
    private const float MinimumPermissibleHealth = 1f;
    [SerializeField] private float _maximumHealth;
    private float _currentMaximumHealth;
    private float _health;

    public float Health => _health;
    public float MaximumHealth => _currentMaximumHealth;
    public event Action Died;

    protected virtual void Awake()
    {
        _maximumHealth = Math.Max(MinimumPermissibleHealth, _maximumHealth);
        _currentMaximumHealth = _maximumHealth;
        _health = _currentMaximumHealth;
    }

    public virtual void ResetHealth()
    {
        _health = _maximumHealth;
    }

    internal virtual void TakeDamage(float damage)
    {
        if (damage < 0 || _health <= 0)
            return;

        _health -= damage;

        if (_health <= 0)
        {
            _health = 0;
            Died?.Invoke();
        }
    }
}