using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{
    [SerializeField] private Enemy _prefabEnemy;
    [SerializeField] private int _defaultCapacity = 30;
    [SerializeField] private int _maximumPoolSize = 70;

    private IObjectPool<Enemy> _pool;

    public IObjectPool<Enemy> Pool => _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Enemy>(
            createFunc: CreateEnemy,
            actionOnGet: OnGetFromPool,
            actionOnRelease: OnReleaseToPool,
            actionOnDestroy: OnDestroyEnemy,
            collectionCheck: true,
            defaultCapacity: _defaultCapacity,
            maxSize: _maximumPoolSize
        );
    }

    private Enemy CreateEnemy()
    {
        Enemy enemy = Instantiate(_prefabEnemy, transform);
        enemy.Died += OnEnemyDied;
        return enemy;
    }

    private void OnGetFromPool(Enemy enemy)
    {
        enemy.ResetState();
        enemy.gameObject.SetActive(true);
    }

    private void OnReleaseToPool(Enemy enemy)
    {
        enemy.gameObject.SetActive(false);
    }

    private void OnDestroyEnemy(Enemy enemy)
    {
        enemy.Died -= OnEnemyDied;
        Destroy(enemy.gameObject);
    }

    private void OnEnemyDied(AbstractEnemy enemy)
    {
        _pool.Release((Enemy)enemy);
    }
}