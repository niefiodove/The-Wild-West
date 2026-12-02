using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyAnimator))]
[RequireComponent(typeof(Collider))]
public abstract class AbstractEnemy : MonoBehaviour
{
    [Header("Score Settings")]
    [SerializeField] private int _baseScoreReward = 1;

    [Header("Death Settings")]
    [SerializeField] private float _deathReturnDelay = 2.5f;

    protected EnemyHealth Health { get; private set; }
    protected EnemyAnimator EnemyAnimator { get; private set; }
    protected Collider EnemyCollider { get; private set; }
    protected Rigidbody EnemyRigidbody { get; private set; }

    private Coroutine _deathCoroutine;
    private float _spawnTime;
    private float _deathTime;

    public int BaseScoreReward => _baseScoreReward;
    public float AliveDuration => (_deathTime > 0f ? _deathTime : Time.time) - _spawnTime;

    public event Action<AbstractEnemy> DeathStarted;
    public event Action<AbstractEnemy> Died;

    protected virtual void Awake()
    {
        Health = GetComponent<EnemyHealth>();
        EnemyAnimator = GetComponent<EnemyAnimator>();
        EnemyCollider = GetComponent<Collider>();
        EnemyRigidbody = GetComponent<Rigidbody>();
    }

    protected virtual void OnEnable()
    {
        Health.Died += OnHealthDied;
    }

    protected virtual void OnDisable()
    {
        Health.Died -= OnHealthDied;

        if (_deathCoroutine != null)
        {
            StopCoroutine(_deathCoroutine);
            _deathCoroutine = null;
        }
    }

    public virtual void Initialize()
    {
        _spawnTime = Time.time;
        _deathTime = 0f;

        Health.ResetHealth();

        EnemyCollider.enabled = true;
        if (EnemyRigidbody != null)
            EnemyRigidbody.isKinematic = false;

        SetupAnimator();
        EnemyAnimator.SetDead(false);
    }

    protected virtual void SetupAnimator()
    {
        Animator modelAnimator = GetComponentInChildren<Animator>();
        EnemyAnimator.SetAnimator(modelAnimator);
    }

    protected abstract void OnDeathStarted();

    protected virtual void OnDeathFinished()
    {
        Died?.Invoke(this);
    }

    private void OnHealthDied()
    {
        if (_deathCoroutine != null)
            return;

        _deathCoroutine = StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        _deathTime = Time.time;
        OnDeathStarted();
        DeathStarted?.Invoke(this);

        EnemyCollider.enabled = false;
        if (EnemyRigidbody != null)
            EnemyRigidbody.isKinematic = true;

        EnemyAnimator.SetDead(true);

        yield return new WaitForSeconds(_deathReturnDelay);

        _deathCoroutine = null;
        OnDeathFinished();
    }
}