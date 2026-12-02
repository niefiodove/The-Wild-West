using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarView : MonoBehaviour
{
    private const float MinNormalizedHealth = 0f;
    private const float MaxNormalizedHealth = 1f;

    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private Slider _healthSlider;

    [Header("Animation")]
    [SerializeField] private float _smoothSpeed = 2f;

    private Coroutine _smoothCoroutine;

    private void Awake()
    {
        if (_healthSlider != null)
        {
            _healthSlider.minValue = MinNormalizedHealth;
            _healthSlider.maxValue = MaxNormalizedHealth;
            _healthSlider.value = MaxNormalizedHealth;
        }
    }

    private void OnEnable()
    {
        if (_playerHealth != null)
            _playerHealth.HealthChanged += OnHealthChanged;
    }

    private void OnDisable()
    {
        if (_playerHealth != null)
            _playerHealth.HealthChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(float currentHealth, float maxHealth)
    {
        if (_healthSlider == null || maxHealth <= 0f)
            return;

        float targetNormalizedHealth = Mathf.Clamp01(currentHealth / maxHealth);

        if (_smoothCoroutine != null)
            StopCoroutine(_smoothCoroutine);

        _smoothCoroutine = StartCoroutine(SmoothChangeRoutine(targetNormalizedHealth));
    }

    private IEnumerator SmoothChangeRoutine(float targetValue)
    {
        while (!Mathf.Approximately(_healthSlider.value, targetValue))
        {
            _healthSlider.value = Mathf.MoveTowards(
                _healthSlider.value,
                targetValue,
                _smoothSpeed * Time.deltaTime
            );

            yield return null;
        }

        _healthSlider.value = targetValue;
        _smoothCoroutine = null;
    }
}