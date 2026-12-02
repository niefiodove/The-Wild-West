using TMPro;
using UnityEngine;

public class EndGamePanelView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private EnemySpawner _enemySpawner;

    [Header("UI Texts")]
    [SerializeField] private TMP_Text _finalScoreText;
    [SerializeField] private TMP_Text _completedWavesText;

    private void OnEnable()
    {
        if (_finalScoreText != null && _scoreCounter != null)
        {
            _finalScoreText.text = $"Набрано очков: {_scoreCounter.TotalScore}";
        }

        if (_completedWavesText != null && _enemySpawner != null)
        {
            _completedWavesText.text = $"Пройдено волн: {_enemySpawner.CompletedWavesCount} из {_enemySpawner.TotalWavesCount}";
        }
    }
}