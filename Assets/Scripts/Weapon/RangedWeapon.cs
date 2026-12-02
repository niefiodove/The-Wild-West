using UnityEngine;

public class RangedWeapon : AbstractWeapon
{
    [Header("Ranged Settings")]
    [SerializeField] protected float _maxDistance = 50f;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private ParticleSystem _muzzleParticle;

    public override bool IsRanged => true;

    protected override void PerformAttack(Vector3 direction)
    {
        if (_muzzleParticle != null)
            _muzzleParticle.Play();

        Vector3 origin = _muzzlePoint != null ? _muzzlePoint.position : transform.position;

        if (Physics.Raycast(origin, direction, out RaycastHit hitInfo,
                _maxDistance, _layerMask, QueryTriggerInteraction.Ignore))
        {
            var health = hitInfo.collider.GetComponentInParent<AbstractHealth>();
            if (health != null)
            {
                if (_hitParticle != null)
                    Instantiate(_hitParticle, hitInfo.point, Quaternion.LookRotation(hitInfo.normal));

                health.TakeDamage(_damage);
            }
        }
    }
}