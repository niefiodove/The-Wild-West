using UnityEngine;

public class ShotgunStabilizer : AbstractWeaponStabilizer
{
    private const float MinDirectionSqrMagnitude = 0.0001f;

    [Header("Dots on a shotgun")]
    [SerializeField] private Transform _foregripPoint;

    protected override bool CanStabilize()
    {
        return base.CanStabilize() && _shootersLeftHand != null && _foregripPoint != null;
    }

    protected override void ApplyWeaponRotation()
    {
        Vector3 directionToLeftHand = _shootersLeftHand.position - _handlePoint.position;
        Vector3 directionOfShotgun = _foregripPoint.position - _handlePoint.position;

        if (directionToLeftHand.sqrMagnitude < MinDirectionSqrMagnitude || directionOfShotgun.sqrMagnitude < MinDirectionSqrMagnitude)
            return;

        Quaternion targetRotation = Quaternion.FromToRotation(directionOfShotgun, directionToLeftHand);
        transform.rotation = targetRotation * transform.rotation;
    }
}