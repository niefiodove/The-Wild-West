using UnityEngine;

[RequireComponent(typeof(EnemyMuver))]
[RequireComponent(typeof(EnemyAnimator))]
public class EnemyAttacker : MonoBehaviour
{
    private const float HitHeightOffset = 1f;
    private const float HitForwardOffsetMultiplier = 0.6f;
    private const float HitSphereRadiusMultiplier = 0.5f;

    [SerializeField] private float _damage = 10f;
    [SerializeField] private float _attackCooldown = 1.5f;
    [SerializeField] private float _attackRange = 1.8f;
    [SerializeField] private LayerMask _playerLayer;

    private EnemyMuver _mover;
    private EnemyAnimator _animator;
    private float _nextAttackTime;
    private bool _canAttack = true;

    private void Awake()
    {
        _mover = GetComponent<EnemyMuver>();
        _animator = GetComponent<EnemyAnimator>();
    }

    public void ResetAttacker()
    {
        _canAttack = true;
        _nextAttackTime = 0f;
    }

    public void StopAttacking()
    {
        _canAttack = false;
    }

    private void Update()
    {
        if (!_canAttack)
            return;

        if (_mover.IsInAttackRange && Time.time >= _nextAttackTime)
        {
            _nextAttackTime = Time.time + _attackCooldown;
            _animator.TriggerAttack();
        }
    }

    public void DealDamage()
    {
        if (!_canAttack)
            return;

        Vector3 hitOrigin = transform.position
            + Vector3.up * HitHeightOffset
            + transform.forward * (_attackRange * HitForwardOffsetMultiplier);

        Collider[] hits = Physics.OverlapSphere(
            hitOrigin,
            _attackRange * HitSphereRadiusMultiplier,
            _playerLayer,
            QueryTriggerInteraction.Ignore
        );

        foreach (var hit in hits)
        {
            var health = hit.GetComponentInParent<AbstractHealth>();
            if (health != null)
            {
                health.TakeDamage(_damage);
                break;
            }
        }
    }
}