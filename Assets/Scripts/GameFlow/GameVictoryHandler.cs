using UnityEngine;

public class GameVictoryHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner _enemySpawner;
    [SerializeField] private GameEndController _gameEndController;

    private void OnEnable()
    {
        if (_enemySpawner != null)
            _enemySpawner.AllWavesCompleted += OnAllWavesCompleted;
    }

    private void OnDisable()
    {
        if (_enemySpawner != null)
            _enemySpawner.AllWavesCompleted -= OnAllWavesCompleted;
    }

    private void OnAllWavesCompleted()
    {
        if (_gameEndController != null)
            _gameEndController.TriggerVictory();
    }
}