using UnityEngine;

public class MeleeWeaponStabilizer : AbstractWeaponStabilizer
{
    [Header("Rotation setting")]
    [SerializeField] private Vector3 _localRotationOffset = Vector3.zero;

    protected override void ApplyWeaponRotation()
    {
        transform.rotation = _shootersRightHand.rotation * Quaternion.Euler(_localRotationOffset);
    }
}