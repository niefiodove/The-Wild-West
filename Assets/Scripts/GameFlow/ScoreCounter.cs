using System;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    private const float InstantKillThresholdSeconds = 1f;
    private const int MinScoreMultiplier = 1;
    private const int MultiplierOffset = 1;

    [Header("Multiplier Settings")]
    [SerializeField] private float _bonusWindowSeconds = 20f;
    [SerializeField] private int _firstSecondInstantScore = 100;

    private int _totalScore;

    public int TotalScore => _totalScore;
    public event Action<int> ScoreChanged;

    private void Start()
    {
        ScoreChanged?.Invoke(_totalScore);
    }

    public void RegisterEnemyKill(AbstractEnemy enemy)
    {
        if (enemy == null)
            return;

        int earnedPoints = CalculatePoints(enemy.BaseScoreReward, enemy.AliveDuration);
        _totalScore += earnedPoints;

        ScoreChanged?.Invoke(_totalScore);
    }

    private int CalculatePoints(int baseReward, float aliveDuration)
    {
        if (aliveDuration <= InstantKillThresholdSeconds)
            return _firstSecondInstantScore * baseReward;

        if (aliveDuration >= _bonusWindowSeconds)
            return baseReward;

        int secondNumber = Mathf.CeilToInt(aliveDuration);
        int maxMultiplier = Mathf.CeilToInt(_bonusWindowSeconds) + MultiplierOffset;
        int multiplier = Mathf.Max(MinScoreMultiplier, maxMultiplier - secondNumber);

        return baseReward * multiplier;
    }
}