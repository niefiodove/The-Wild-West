using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class MeleeWeapon : AbstractWeapon
{
    private const int SingleLayerBit = 1;
    private const int EmptyLayerMask = 0;

    private Collider _hitCollider;
    private readonly HashSet<AbstractHealth> _damagedTargets = new HashSet<AbstractHealth>();

    private void Awake()
    {
        _hitCollider = GetComponent<Collider>();
        _hitCollider.isTrigger = true;
        _hitCollider.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
    }

    private void OnDisable()
    {
        DisableHitbox();
    }

    public override void CancelAttack()
    {
        DisableHitbox();
    }

    public void EnableHitbox()
    {
        _damagedTargets.Clear();
        _hitCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        if (_hitCollider != null)
            _hitCollider.enabled = false;

        _damagedTargets.Clear();
    }

    protected override void PerformAttack(Vector3 direction) { }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsInLayerMask(other.gameObject.layer))
            return;

        var health = other.GetComponentInParent<AbstractHealth>();
        if (health != null && !_damagedTargets.Contains(health))
        {
            _damagedTargets.Add(health);
            health.TakeDamage(_damage);

            if (_hitParticle != null)
            {
                Vector3 hitPoint = other.ClosestPoint(transform.position);
                Instantiate(_hitParticle, hitPoint, Quaternion.identity);
            }
        }
    }

    private bool IsInLayerMask(int layer)
    {
        return (_layerMask.value & (SingleLayerBit << layer)) != EmptyLayerMask;
    }
}