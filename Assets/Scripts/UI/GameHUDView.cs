using TMPro;
using UnityEngine;

public class GameHUDView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private EnemySpawner _enemySpawner;

    [Header("UI Elements")]
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _waveCountdownText;

    private void Awake()
    {
        if (_waveCountdownText != null)
            _waveCountdownText.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (_scoreCounter != null)
            _scoreCounter.ScoreChanged += OnScoreChanged;

        if (_enemySpawner != null)
        {
            _enemySpawner.IntermissionTick += OnIntermissionTick;
            _enemySpawner.IntermissionFinished += OnIntermissionFinished;
        }
    }

    private void OnDisable()
    {
        if (_scoreCounter != null)
            _scoreCounter.ScoreChanged -= OnScoreChanged;

        if (_enemySpawner != null)
        {
            _enemySpawner.IntermissionTick -= OnIntermissionTick;
            _enemySpawner.IntermissionFinished -= OnIntermissionFinished;
        }
    }

    private void OnScoreChanged(int newScore)
    {
        if (_scoreText != null)
            _scoreText.text = $"Очки: {newScore}";
    }

    private void OnIntermissionTick(float secondsLeft)
    {
        if (_waveCountdownText == null)
            return;

        if (!_waveCountdownText.gameObject.activeSelf)
            _waveCountdownText.gameObject.SetActive(true);

        int displaySeconds = Mathf.CeilToInt(secondsLeft);
        _waveCountdownText.text = $"Следующая волна через: {displaySeconds}";
    }

    private void OnIntermissionFinished()
    {
        if (_waveCountdownText != null)
            _waveCountdownText.gameObject.SetActive(false);
    }
}