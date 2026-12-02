using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
[RequireComponent(typeof(CharactersAnimator))]
public class PlayerDeathHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameEndController _gameEndController;

    [Header("Death Settings")]
    [SerializeField, Range(0.1f, 1f)] private float _deathTimeScale = 0.35f;

    private PlayerHealth _health;
    private CharactersAnimator _animator;

    private void Awake()
    {
        _health = GetComponent<PlayerHealth>();
        _animator = GetComponent<CharactersAnimator>();
    }

    private void OnEnable()
    {
        _health.Died += OnPlayerDied;
    }

    private void OnDisable()
    {
        _health.Died -= OnPlayerDied;
    }

    private void OnPlayerDied()
    {
        _animator.TriggerRun(false, 0f);
        _animator.SetDie(true);

        if (_gameEndController != null)
            _gameEndController.TriggerDeath(_deathTimeScale);
    }
}