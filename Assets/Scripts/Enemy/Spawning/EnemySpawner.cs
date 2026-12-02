using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private const int OneBasedIndexOffset = 1;
    private const float SpawnPointGizmoRadius = 0.5f;
    private static readonly Color SpawnPointGizmoColor = new Color(1f, 0.2f, 0.2f, 0.6f);

    [Serializable]
    public struct Wave
    {
        public string Name;
        [Min(1)] public int EnemyCount;
        [Min(0.05f)] public float SpawnInterval;
        [Min(0f)] public float DelayAfterWave;

        [Header("Boss Settings")]
        public AbstractEnemy BossPrefab;
        [Min(1)] public int BossSpawnEnemyNumber;
    }

    [Header("References")]
    [SerializeField] private EnemyPool _enemyPool;
    [SerializeField] private ScoreCounter _scoreCounter;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField, Min(0f)] private float _spawnSpreadRadius = 1.5f;

    [Header("Wave Settings")]
    [SerializeField] private bool _waitForWaveClear = true;
    [SerializeField]
    private Wave[] _waves = new Wave[]
    {
        new Wave { Name = "Волна 1", EnemyCount = 20, SpawnInterval = 1.0f, DelayAfterWave = 5f, BossPrefab = null, BossSpawnEnemyNumber = 1 },
        new Wave { Name = "Волна 2", EnemyCount = 25, SpawnInterval = 0.8f, DelayAfterWave = 5f, BossPrefab = null, BossSpawnEnemyNumber = 16 },
        new Wave { Name = "Волна 3", EnemyCount = 30, SpawnInterval = 0.6f, DelayAfterWave = 0f, BossPrefab = null, BossSpawnEnemyNumber = 20 }
    };

    private readonly HashSet<AbstractEnemy> _aliveEnemies = new HashSet<AbstractEnemy>();

    public int CompletedWavesCount { get; private set; }
    public int TotalWavesCount => _waves != null ? _waves.Length : 0;

    public event Action<int, int> WaveStarted;
    public event Action<float> IntermissionTick;
    public event Action IntermissionFinished;
    public event Action AllWavesCompleted;

    private void Start()
    {
        if (_spawnPoints == null || _spawnPoints.Length == 0)
        {
            return;
        }

        if (_waves == null || _waves.Length == 0)
        {
            return;
        }

        StartCoroutine(RunWavesRoutine());
    }

    private IEnumerator RunWavesRoutine()
    {
        for (int i = 0; i < _waves.Length; i++)
        {
            Wave currentWave = _waves[i];
            int waveNumber = i + OneBasedIndexOffset;
            WaveStarted?.Invoke(waveNumber, _waves.Length);

            WaitForSeconds spawnDelay = new WaitForSeconds(currentWave.SpawnInterval);

            for (int j = 0; j < currentWave.EnemyCount; j++)
            {
                int currentEnemyNumber = j + OneBasedIndexOffset;

                SpawnRegularEnemy();

                if (currentWave.BossPrefab != null && currentEnemyNumber == currentWave.BossSpawnEnemyNumber)
                    SpawnBoss(currentWave.BossPrefab);

                yield return spawnDelay;
            }

            if (_waitForWaveClear)
                yield return new WaitUntil(() => _aliveEnemies.Count == 0);

            CompletedWavesCount = waveNumber;

            int lastWaveIndex = _waves.Length - OneBasedIndexOffset;

            if (i < lastWaveIndex && currentWave.DelayAfterWave > 0f)
            {
                float remainingDelay = currentWave.DelayAfterWave;

                while (remainingDelay > 0f)
                {
                    IntermissionTick?.Invoke(remainingDelay);
                    yield return null;
                    remainingDelay -= Time.deltaTime;
                }

                IntermissionFinished?.Invoke();
            }
        }

        AllWavesCompleted?.Invoke();
    }

    private void SpawnRegularEnemy()
    {
        Enemy enemy = _enemyPool.Pool.Get();
        Transform point = GetRandomSpawnPoint();
        enemy.transform.SetPositionAndRotation(GetPositionAroundPoint(point), point.rotation);

        RegisterAliveEnemy(enemy);
    }

    private void SpawnBoss(AbstractEnemy bossPrefab)
    {
        Transform point = GetRandomSpawnPoint();
        AbstractEnemy boss = Instantiate(bossPrefab, GetPositionAroundPoint(point), point.rotation);
        boss.Initialize();

        RegisterAliveEnemy(boss);
    }

    private Transform GetRandomSpawnPoint()
    {
        int randomIndex = UnityEngine.Random.Range(0, _spawnPoints.Length);
        return _spawnPoints[randomIndex];
    }

    private Vector3 GetPositionAroundPoint(Transform point)
    {
        if (_spawnSpreadRadius <= 0f)
            return point.position;

        Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * _spawnSpreadRadius;
        return new Vector3(
            point.position.x + randomCircle.x,
            point.position.y,
            point.position.z + randomCircle.y
        );
    }

    private void RegisterAliveEnemy(AbstractEnemy enemy)
    {
        if (_aliveEnemies.Add(enemy))
        {
            enemy.DeathStarted += OnAnyEnemyDeathStarted;
        }
    }

    private void OnAnyEnemyDeathStarted(AbstractEnemy enemy)
    {
        enemy.DeathStarted -= OnAnyEnemyDeathStarted;

        if (_aliveEnemies.Remove(enemy))
        {
            if (_scoreCounter != null)
                _scoreCounter.RegisterEnemyKill(enemy);
        }
    }

    private void OnDrawGizmos()
    {
        if (_spawnPoints == null)
            return;

        Gizmos.color = SpawnPointGizmoColor;

        foreach (Transform point in _spawnPoints)
        {
            if (point != null)
            {
                Gizmos.DrawSphere(point.position, SpawnPointGizmoRadius);
                Gizmos.DrawWireSphere(point.position, _spawnSpreadRadius);
            }
        }
    }
}