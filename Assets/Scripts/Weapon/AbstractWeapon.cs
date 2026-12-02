using UnityEngine;

public abstract class AbstractWeapon : MonoBehaviour
{
    [Header("Base Settings")]
    [SerializeField] protected float _damage = 10f;
    [SerializeField] protected LayerMask _layerMask;
    [SerializeField] protected ParticleSystem _hitParticle;
    [SerializeField] private float _attackCooldown = 0.5f;

    private float _nextAttackTime;

    public virtual bool IsRanged => false;

    public bool TryAttack(Vector3 direction)
    {
        if (!CanAttack())
            return false;

        PerformAttack(direction);
        return true;
    }

    public virtual void CancelAttack() { }

    protected bool CanAttack()
    {
        if (Time.time < _nextAttackTime)
            return false;

        _nextAttackTime = Time.time + _attackCooldown;
        return true;
    }

    protected abstract void PerformAttack(Vector3 direction);
}