using UnityEngine;

public abstract class AbstractWeaponStabilizer : MonoBehaviour
{
    [Header("Hand References")]
    [SerializeField] protected Transform _shootersRightHand; 
    [SerializeField] protected Transform _shootersLeftHand;

    [Header("Weapon Anchor Points")]
    [SerializeField] protected Transform _handlePoint;

    protected virtual void LateUpdate()
    {
        if (!CanStabilize())
            return;

        AlignHandleToRightHand();
        ApplyWeaponRotation();
    }

    protected virtual bool CanStabilize()
    {
        return _shootersRightHand != null && _handlePoint != null;
    }

    protected abstract void ApplyWeaponRotation();

    private void AlignHandleToRightHand()
    {
        Vector3 weaponOffset = transform.position - _handlePoint.position;
        transform.position = _shootersRightHand.position + weaponOffset;
    }
}